---
name: add-endpoint
description: Add or change an API endpoint in this WebApi shop project, following REST principles (resource routes, the right HTTP method, the right status code), passing the call through every layer (Controller -> Service -> Repository -> ShopContext), returning Task<ActionResult<DTO>> mapped with AutoMapper, and turning what the service returns (null, empty list, false) into the right HTTP status. Use this whenever the user asks to add, create, write or change an endpoint, action, route, controller, GET/POST/PUT/DELETE, CRUD, or "an API for X" in this repo, even if they mention only the controller.
---

# Add an endpoint

An endpoint in this repo is never "just a controller method". Each one goes through every layer, so the controller never touches the database and the database never touches DTOs:

```
Controller (DTO <-> Entity via AutoMapper, HTTP status)      WebApi/Controllers/
  -> IXService / XService        (business logic)            Services/      namespace Services
    -> IXRepository / XRepository (EF Core queries)          Repository/    namespace Repository
      -> ShopContext / Entities                              Repository/ShopContext.cs, Entity/
```

Follow the steps in order, from the bottom layer up, so every layer compiles against the one below it.
All code also follows `.claude/rules/clean-code.md`.

## REST principles (required)

Every endpoint must follow REST principles. Decide the route, method and status codes with these rules before writing any code:

- **Resources, not actions.** The URL names a resource with a plural noun: `api/[controller]` on a plural controller (`ProductsController` -> `/api/Products`). Never put a verb in the route (`/api/Products/GetAll`, `/api/Orders/Create`, `/api/Users/Delete/5` are wrong).
- **The HTTP method is the action:**

| Method | Route | Meaning |
|---|---|---|
| `GET` | `/api/Products` | list (filters in the query string) |
| `GET` | `/api/Products/{id}` | one resource |
| `POST` | `/api/Products` | create a new resource |
| `PUT` | `/api/Products/{id}` | update the existing resource |
| `DELETE` | `/api/Products/{id}` | delete the resource |

- **One resource is identified by its id in the path**, with a type constraint: `[HttpGet("{id:int}")]`, read as a plain `int id` (never `[FromQuery]`). In `PUT`, the id comes from the route, not from the body.
- **Related resources are nested:** a user's orders are `GET /api/Users/{userId}/Orders`, not `GET /api/Orders/ByUser?userId=...`.
- **Filtering, sorting and paging go in the query string:** `GET /api/Products?categoryIds=3&minPrice=10&position=2`, read with `[FromQuery]`. Optional filters are nullable (`int?`, `string?`) so "not sent" means "no filter". Don't add a separate route for each filter.
- **Safe and idempotent methods:** `GET` never changes data. `GET`, `PUT` and `DELETE` give the same result when repeated; only `POST` creates something new each time.
- **Stateless:** each request carries everything it needs (ids, body). Don't keep per-client state on the server between requests.
- **The status code tells the result** (see the table in step 5): `201 Created` with a `Location` header (`CreatedAtAction`) for a new resource, `404` for a missing one, `400` for invalid input, `204` for a successful delete. Never return `200 OK` with an error message in the body, and never `204 NoContent` for "not found".
- **JSON representations through DTOs:** the request and response bodies are DTOs, and the same resource has the same response shape in every action.

## 1. Read before writing

Open the existing files for the feature: `Repository/IXRepository.cs`, `Repository/XRepository.cs`, `Services/IXService.cs`, `Services/XService.cs`, `WebApi/Controllers/XController.cs`, the DTO in `DTOs/`, and `WebApi/AutoMapping.cs`. Reuse a method that already exists instead of adding a duplicate.

- Check the `DbSet` and entity names in `Repository/ShopContext.cs`: `Products` (`Product`), `Categories` (`Category`), `Orders` (`Order`), `OrderItems` (`OrderItem`), `Users` (`User`).
- Check the namespace of the file you open: most of the Repository project uses `namespace Repository`, but `CategoryRepository` / `ICategoryRepository` use `namespace Repositories`. New files use `namespace Repository`.
- Check the front end: `WebApi/wwwroot/*.js` calls `/api/users/login`, `/api/users/signup`, `PUT /api/users/{id}` and `/api/Password`. If you change one of these routes, its status codes or its response shape, tell the user which page it breaks.
- The project is database-first. If the endpoint needs a new table or column, stop and ask the user: the table is created in SQL Server, and `Entity/*.cs` + `ShopContext.cs` are regenerated with EF Core Power Tools (`Repository/efpt.config.json`). Regenerating overwrites hand-added data annotations (e.g. `[EmailAddress]` in `Entity/User.cs`) — check `git diff` afterwards.

## 2. Repository

Add the method to `IXRepository` and implement it in `XRepository`.

- Use `async` with EF Core async calls (`ToListAsync`, `FirstOrDefaultAsync`, `FindAsync`, `SaveChangesAsync`). Filter in SQL: never `ToList()` followed by `Find`/`Where`.
- `Include` every navigation property that the DTO mapping reads (for example `CategoryName` needs `.Include(p => p.Category)`, `OrderItemDTO.ProductName` needs `.Include(o => o.OrderItems).ThenInclude(i => i.Product)`). Without it, the mapped value is null.
- A lookup that can find nothing returns `Task<X?>`, so the null is visible to the layers above.
- Update: load the tracked row, return `null` if it doesn't exist, otherwise copy the values and save:

```csharp
public async Task<Product?> UpdateProduct(int id, Product productToUpdate)
{
    Product? existingProduct = await _shopContext.Products.FindAsync(id);
    if (existingProduct == null)
        return null;

    productToUpdate.Id = id;
    _shopContext.Entry(existingProduct).CurrentValues.SetValues(productToUpdate);
    await _shopContext.SaveChangesAsync();
    return existingProduct;
}
```

- Delete: return `false` when the row doesn't exist, `true` after removing it.

## 3. Service

Add the same method to `IXService` and `XService`. It calls the repository and holds any business rule (validation, calculations, checks across entities — e.g. password strength through `IPasswordValidation`). If there is no rule, it simply passes the call through. It works with entities only, never DTOs, and keeps the nullable return type. Dependencies come through the constructor into `private readonly` fields; never `new` a service.

## 4. DTOs and AutoMapper

- DTOs are positional `record`s in the `DTOs` project (`namespace DTOs`). Use a request DTO for input and a response DTO for output when they differ (`XDTORequest` / `XDTOResponse`). The request DTO has no `Id`. Don't expose entities or passwords.
- Validation attributes (`[Required]`, `[EmailAddress]`, `[MaxLength(50)]` — the DB columns are 50 characters) go on the request record's parameters; `[ApiController]` returns `400` automatically when they fail.
- A response DTO never contains a navigation property that points back to its parent (cycles). Flatten related data (`CategoryName`) or use another response DTO.
- Add every needed map to `WebApi/AutoMapping.cs`. A DTO field that comes from a related entity is mapped with `ForCtorParam` (DTOs are records, so not `ForMember`):

```csharp
CreateMap<Product, ProductDTOResponse>()
    .ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName));
```

## 5. Controller

Rules for every action:

- **Class:** `[Route("api/[controller]")]`, `[ApiController]`, inherits `ControllerBase` (not `Controller`), plural name.
- **Signature:** `public async Task<ActionResult<XDTO>> ...` (or `Task<ActionResult<IEnumerable<XDTO>>>` for lists). No entity, `IActionResult`, or plain `Task` return types.
- **Input:** a body is always a DTO (`[FromBody] XDTORequest`). Route and query values (`id`, filters) may be simple types.
- **Mapping:** DTO -> entity before calling the service, entity -> DTO after, both with the injected `IMapper`. No manual copying of fields.
- **Only the service:** the controller injects `IXService`, `IMapper` and `ILogger<XController>` (its own class as `T`), never a repository or `ShopContext`.
- **Always `await`** the service call.
- **Check what the service returned before mapping it**, and return the matching status:

| Action | Service returned | Return |
|---|---|---|
| GET by id | `null` | `NotFound()` |
| GET by id | entity | `Ok(dto)` |
| GET list | `null` | `NotFound()` |
| GET list | list (even empty) | `Ok(dtos)` |
| POST | `null` (not created) | `BadRequest()` |
| POST | created entity | `CreatedAtAction(nameof(Get), new { id = entity.Id }, dto)` |
| PUT | `null` / `false` (no such row) | `NotFound()` |
| PUT | updated entity | `Ok(dto)` |
| DELETE | `false` | `NotFound()` |
| DELETE | `true` | `NoContent()` |
| Invalid input (rule broken) | – | `BadRequest()` before calling the service |

`ActionResult<XDTO>` accepts `NoContent()`, `NotFound()` and `BadRequest()`, so the signature stays the same for all of them.

- Log meaningful events (created, updated, deleted) with `_logger.LogInformation` and message templates (`"Added order {OrderId}"`), not string interpolation. Never log passwords. Use `LogError` only for real errors: NLog emails every Error-level message.

Example:

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<ProductDTOResponse>> Get(int id)
{
    Product? product = await _productsService.GetProductById(id);
    if (product == null)
        return NotFound();

    ProductDTOResponse productDTO = _mapper.Map<ProductDTOResponse>(product);
    return Ok(productDTO);
}

[HttpPost]
public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDTORequest)
{
    Order order = _mapper.Map<Order>(orderDTORequest);
    Order? createdOrder = await _ordersService.AddOrder(order);
    if (createdOrder == null)
        return BadRequest();

    _logger.LogInformation("Added order {OrderId} for user {UserId}", createdOrder.Id, createdOrder.UserId);
    OrderDTOResponse orderDTO = _mapper.Map<OrderDTOResponse>(createdOrder);
    return CreatedAtAction(nameof(Get), new { id = createdOrder.Id }, orderDTO);
}
```

## 6. Register new classes

A new repository or service pair must be registered in `WebApi/Program.cs`, next to the others, with `Transient` lifetime. Forgetting it is not a build error — it fails at runtime with "Unable to resolve service".

```csharp
builder.Services.AddTransient<IXRepository, XRepository>();
builder.Services.AddTransient<IXService, XService>();
```

## 7. Verify

1. Check the new endpoint against the REST principles above: noun route, correct method, id in the path, filters in the query string, correct status codes.
2. `dotnet build WebApi.slnx` — 0 errors and no new warnings in the files you touched.
3. Add a request for each new action to `WebApi/WebApi.http`, using the existing `@WebApi_HostAddress` variable.
4. Start the API in the background (`dotnet run --project WebApi --launch-profile http`, listening on http://localhost:5058) and call the new endpoint with `curl`. Check both the success case and the "not found"/invalid case return the status from the table.
5. The database is the real LocalDB `Shop`. Before calling a POST/PUT/DELETE, ask the user, and tell them which rows it will change.
6. Stop the API (`taskkill //IM WebApi.exe //F`). Don't commit, and never stage `bin/`, `obj/` or `.vs/`.

Finish by listing every file you changed, layer by layer, so the user can see the call goes through all of them.

## Existing code

Some current endpoints break these rules. Fix them only when the user asks, or when you are changing that endpoint anyway; mention them otherwise:

- Every GET by id returns `NoContent()` instead of `NotFound()` when nothing is found (`Users`, `Products`, `Category`, `Orders`).
- `GET /api/Products/{id}` reads the id with `[FromQuery]` (always 0), returns the entity instead of the DTO, and its signature is `ActionResult<Product>`.
- `CategoryController` is singular, inherits `Controller`, and `Get` returns the entity.
- `POST /api/Orders` returns plain `Task` — no `201` and no body.
- `PUT /api/Users/{id}` doesn't `await` the update, returns `IActionResult`, and always answers `Ok`.
- `ProductsController` injects `ILogger<UsersController>`.
- `/api/users/login` and `/api/users/signup` are action routes; the front end depends on them, so don't rename them without the user's approval.
