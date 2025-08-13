namespace CQRS_MediatR.Models
{
    public static class AppDBContext
    {
        public static List<Product> ProductList { get; set; } = new();

        static AppDBContext()
        {
            ProductList.Add(new Product
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                Name = "Test Product",
                Price = 199,
                Quantity = 1,
            });
        }
    }
}
