using Entity;

namespace Tests
{
    // Valid entities. Each test states only the values that matter to it.
    internal static class TestData
    {
        public const string StrongPassword = "Tq8#vLm2!pZr";

        public static Category CreateCategory(string name = "Books", int id = 0)
        {
            return new Category { Id = id, CategoryName = name };
        }

        public static Product CreateProduct(
            Category category, string name = "Product", double price = 10, string description = "Description", int id = 0)
        {
            return new Product
            {
                Id = id,
                Category = category,
                CategoryId = category.Id,
                ProductName = name,
                Price = price,
                Description = description,
                ImageName = "image.png"
            };
        }

        public static User CreateUser(
            string email = "dana@example.com", string password = StrongPassword, string firstName = "Dana", int id = 0)
        {
            return new User { Id = id, Email = email, Password = password, FirstName = firstName, LastName = "Levi" };
        }

        public static OrderItem CreateOrderItem(int productId, int quantity)
        {
            return new OrderItem { ProductId = productId, Quantity = quantity };
        }
    }
}
