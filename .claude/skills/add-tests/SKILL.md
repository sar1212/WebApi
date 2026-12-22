---
name: add-tests
description: Write unit tests (xUnit, Moq, Moq.EntityFrameworkCore) and repository integration tests against a temporary LocalDB database. Use after adding or changing any C# function, class or endpoint in this project, even if the user did not ask for tests, and whenever the user asks for tests (טסטים, בדיקות).
---

# Add tests

Every function with logic gets tests in the same piece of work that creates it. A test is only worth having if it fails when the code is wrong, so the goal is not a high number of tests but catching real mistakes.

**Never the real `Shop` database.** Unit tests mock everything. Integration tests use only the temporary database that `DatabaseFixture` creates and deletes.

All test code also follows `.claude/rules/clean-code.md`.

## 1. Find what needs tests

If the user named a file or function, test that. Otherwise find what is new or changed:

```bash
git status --short
git diff HEAD -- Services Repository WebApi
```

`git diff` does not show untracked (`??`) files, so read those in full. If everything is already committed, look at the last commit with `git show`.

| Code | Test it? |
|---|---|
| Service, repository, controller, middleware | Yes, every public method |
| Private method | Through the public method that uses it |
| AutoMapper map | Through the controller tests, which use the real mapping profile |
| Interface, entity, DTO without logic, `ShopContext`, `Program.cs` | No, there is no logic to break |
| `wwwroot/*.js` | No, the project has no JavaScript tests. Say so, and don't add a framework without asking |

Changed code: update the tests that describe the old behavior and add tests for the new behavior. For a bug fix, add a test that fails without the fix.

## 2. Read before writing

Read the code under test, everything it calls, and the existing test class for the same layer. Match its style.

- One test class per class: `Services/XService.cs` -> `Tests/UnitTests/XServiceTests.cs`, in `namespace Tests.UnitTests`. A repository also gets `Tests/IntegrationTests/XRepositoryIntegrationTests.cs`, in `namespace Tests.IntegrationTests`. If the file exists, add to it, do not create a second one.
- Use a block namespace (`namespace Tests.UnitTests { ... }`), as every test file does, not a file-scoped one.
- `Tests/TestData.cs` creates valid entities (`CreateUser`, `CreateProduct`, ...). A new entity gets a `CreateX` method there, with defaults for every required field.
- `Tests/IntegrationTests/DatabaseFixture.cs` and `IntegrationTestBase.cs` give the integration tests a temporary database.
- `Tests/UnitTests/ControllerTestHelpers.cs` has `CreateMapper`, `AssertOk` and `AssertCreated`. Call them with the class name: `ControllerTestHelpers.AssertOk(...)`.

## 3. Choose the cases

Go over the function line by line. Each `if`, `return`, `throw`, `Where` and `Include` is something that can break, so it needs a test that would notice. Usually:

- **The normal case**, checking the actual values and not only that the result is not null.
- **Not found**: `null`, `false` or an empty list.
- **Each rejected input**, and also that nothing was saved.
- **The edges** of a comparison: for `>=`, a value exactly equal to the limit.
- **The other rows**: an update or delete must not touch them, and a filter must leave some rows out.

A thin pass-through method needs only one or two tests. Don't write tests for what C#, EF Core or Moq do by themselves.

## 4. Write the tests

- Name: `Method_Scenario_ExpectedResult`, for example `AddOrder_MissingUser_ReturnsNullAndSavesNothing`.
- Prepare, call the function once, check. The layout depends on the layer:
  - **Repository tests** (unit and integration) mark the parts with `// Arrange`, `// Act` and `// Assert` comments. Leave out `// Arrange` when there is nothing to prepare, and write `// Act and Assert` when one helper (such as `AssertProducts`) does both.
  - **Service, controller and middleware tests** have no comments: the parts are separated by a blank line, and a short check may call and assert in one line: `Assert.Null(await _service.AddOrder(order));`.
- One behavior per test. When only the values change, use `[Theory]` with `[InlineData]`.
- State only the values that matter to the test, and take the rest from `TestData`.
- Shared data and mock setups go in the constructor. A check repeated in several tests goes in a small private helper with a clear name (`VerifySavedOnceWithSum`, `VerifyNothingWasSaved`, `AssertProducts`).
- Give fixed values a constant: `private const int MissingId = int.MaxValue;` for an id that doesn't exist (in a service test any id that wasn't set up, such as `999`).
- No `if`, loops that calculate the expected result, `Thread.Sleep`, or dependency on another test. Write the expected value as a number or text (`63.5m`), because repeating the formula repeats its mistakes.
- `Xunit` is already imported in every file.

The examples below test a `DeleteProduct` function that returns `true`, or `false` when there is no such product.

### Service: mock the repositories

```csharp
[Theory]
[InlineData(true)]
[InlineData(false)]
public async Task DeleteProduct_ReturnsTheRepositoryAnswer(bool isDeleted)
{
    _repository.Setup(repository => repository.DeleteProduct(5)).ReturnsAsync(isDeleted);

    Assert.Equal(isDeleted, await _service.DeleteProduct(5));
}
```

When the service has a rule, check what reached the repository: `Verify(..., Times.Once)` with `It.Is<Order>(order => order.OrderSum == 63.5m)`, or `Times.Never` when the input is rejected. See `OrdersServiceTests`.

### Repository: a unit test and an integration test

A repository gets tests of two kinds, as the course teacher showed.

**Unit test** (`Tests/UnitTests/XRepositoryTests.cs`): mock `ShopContext` with `Moq.EntityFrameworkCore`. Give every entity an `Id`, because nothing generates it.

```csharp
private const int MissingId = int.MaxValue;

private readonly Category _books = TestData.CreateCategory("Books", id: 1);
private readonly Mock<ShopContext> _mockContext = new();
private readonly List<Product> _products = [];
private readonly ProductsRepository _repository;

public ProductsRepositoryTests()
{
    _mockContext.Setup(context => context.Products).ReturnsDbSet(_products);
    _repository = new ProductsRepository(_mockContext.Object);
}

[Fact]
public async Task DeleteProduct_MissingProduct_ReturnsFalseAndSavesNothing()
{
    // Arrange
    _products.Add(TestData.CreateProduct(_books, "Atlas", id: 1));

    // Act
    bool isDeleted = await _repository.DeleteProduct(MissingId);

    // Assert
    Assert.False(isDeleted);
    _mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
}
```

`ReturnsDbSet` is only a list: `Include` does nothing, `Add` and `SaveChangesAsync` change nothing, and there is no change tracker (`Entry(...)`). Use it for filters, ordering, paging and "not found", and check adding and saving with `Verify`. Use `FirstOrDefaultAsync` rather than `FindAsync`, which the mock doesn't support.

Check an add through the mocked `DbSet` that `ReturnsDbSet` created, as in `UsersRepositoryTests`:

```csharp
Mock.Get(_mockContext.Object.Users).Verify(users => users.AddAsync(user, It.IsAny<CancellationToken>()), Times.Once);
_mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
```

When a case can't be tested with the mock (a successful update that uses the change tracker, raw SQL), write a short comment in the unit test class that says so and that it is tested in the integration class. See `UsersRepositoryTests.UpdateUser_MissingUser_ReturnsNullAndDoesNotSave` and `RatingDLTests`.

**Integration test** (`Tests/IntegrationTests/XRepositoryIntegrationTests.cs`): put `[Trait("Category", "Integration")]` on the class, so `--filter "Category!=Integration"` leaves it out. Inherit `IntegrationTestBase` and pass `Context` to the repository. `DatabaseFixture` creates a new LocalDB database `Shop_Test_<guid>` for the class and deletes it at the end, and the tables are emptied before each test. Add rows with `Save(...)` and check them with `Read(...)`: they use a separate context, so a missing `Include` or `SaveChangesAsync` is caught. Ids come from the database, so don't set them in `TestData`; take them from the saved entity (`atlas.Id`).

```csharp
using Entity;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Tests.IntegrationTests
{
    [Trait("Category", "Integration")]
    public class ProductsRepositoryIntegrationTests : IntegrationTestBase
    {
        private readonly Category _books = TestData.CreateCategory("Books");
        private readonly ProductsRepository _repository;

        public ProductsRepositoryIntegrationTests(DatabaseFixture database) : base(database)
        {
            _repository = new ProductsRepository(Context);
        }

        [Fact]
        public async Task DeleteProduct_ExistingProduct_DeletesOnlyThatProduct()
        {
            // Arrange
            Product atlas = TestData.CreateProduct(_books, "Atlas");
            await Save(atlas, TestData.CreateProduct(_books, "Diary"));

            // Act
            bool isDeleted = await _repository.DeleteProduct(atlas.Id);

            // Assert
            Product remainingProduct = await Read(context => context.Products.SingleAsync());
            Assert.True(isDeleted);
            Assert.Equal("Diary", remainingProduct.ProductName);
        }
    }
}
```

Put here what only SQL Server does: `Include`, saving, the change tracker, foreign keys, column lengths, letter case in text comparisons, raw SQL (`RatingDL`), `ExecuteUpdateAsync` and `ExecuteDeleteAsync`. Never point a test at the real `Shop` database. A new table must also be emptied in `IntegrationTestBase.InitializeAsync`, children before parents.

A class that opens its own connection from the configuration, like `RatingDL`, gets the temporary database through `ConnectionString` from `IntegrationTestBase`:

```csharp
IConfiguration configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Shop"] = ConnectionString })
    .Build();
_ratingDL = new RatingDL(configuration);
```

### Controller: mock the service, use the real mapper

```csharp
[Fact]
public async Task Delete_ExistingProduct_ReturnsNoContent()
{
    _service.Setup(service => service.DeleteProduct(5)).ReturnsAsync(true);

    Assert.IsType<NoContentResult>(await _controller.Delete(5));
}

[Fact]
public async Task Delete_MissingProduct_ReturnsNotFound()
{
    _service.Setup(service => service.DeleteProduct(99)).ReturnsAsync(false);

    Assert.IsType<NotFoundResult>(await _controller.Delete(99));
}
```

- Test every status code the action can return.
- `ActionResult<XDTO>` keeps the result in `.Result`. For `200` and `201` use `AssertOk` and `AssertCreated`, and compare all the DTO fields, so a wrong mapping is caught.
- For an action that receives a DTO, check that its values reach the service: catch what the service received with `.Callback(...)` in a field, then compare every field. See `ProductsControllerTests`:

  ```csharp
  _service.Setup(service => service.GetProducts(It.IsAny<ProductFilter>()))
      .Callback((ProductFilter filter) => _receivedFilter = filter)
      .ReturnsAsync(new ProductsPage { Products = [CreateBook()], TotalCount = 42 });
  ```

- `[Required]`, `[Range]` and similar attributes are checked by ASP.NET before the action runs, so calling the action directly does not test them.
- Only if the controller's constructor takes a logger (`OrdersController`, `UsersController`), pass `NullLogger<XController>.Instance`.

### Middleware

Use `DefaultHttpContext` and a `RequestDelegate` written in the test. See `ErrorHandlingMiddlewareTests` and `RatingMiddlewareTests`. To check the order of the calls, add to a `List<string>` from the mock's `Callback` and from the `RequestDelegate`. To check that something was logged, use a `Mock<ILogger<T>>` and verify `Log` with the expected `LogLevel` (see `Invoke_SavingFails_LogsAWarningAndStillCallsTheNextMiddleware`); otherwise pass `NullLogger<T>.Instance`.

## 5. Run

```bash
dotnet test WebApi.slnx                                      # all the tests
dotnet test WebApi.slnx --filter "Category!=Integration"     # only the unit tests
dotnet test WebApi.slnx --filter "Category=Integration"      # only the integration tests
```

The integration tests need LocalDB (`(localdb)\MSSQLLocalDB`) to be running. If they fail to connect, tell the user instead of skipping them.

All the tests must pass, the old ones too, with no new warnings. If the build says a file is in use, the API is running: ask the user to stop it.

When a test fails, find out who is wrong. If the test is wrong, fix the test. If the code is wrong, you found a bug: never change the expected value just to make the test pass. Fix the bug if it is in the code written now. If it is in older code, show it to the user and ask.

## 6. Prove that the tests catch mistakes

A test that has never failed might be checking nothing. For each new function with logic:

1. Break one important thing in the code with a small edit: turn `>=` into `>`, remove an `Include` or `SaveChangesAsync`, return the wrong status.
2. Run only its tests: `dotnet test WebApi.slnx --filter "FullyQualifiedName~ProductsRepository"` runs both kinds; add `&Category!=Integration` for only the unit tests (`--filter "FullyQualifiedName~ProductsRepository&Category!=Integration"`). At least one must fail. If none does, improve the tests.
3. Undo that exact edit. Don't use `git checkout` or `git restore`, because they would also delete the user's uncommitted work.

At the end, run all the tests again and check with `git diff` that no break was left in the code.

## 7. Report

Tell the user, briefly:

- which functions got tests, and what each one checks,
- the result of the last run (passed / failed),
- any bug that was found,
- anything that is not covered, and why.

Don't commit unless the user asks.
