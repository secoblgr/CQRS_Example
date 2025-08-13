namespace CQRS_Example.Models
{
    public static class AppDBContext
    {
        public static List<Product> ProductList { get; set; } = new();
        static AppDBContext()
        {

            ProductList.Add(new Product
            {
                Id = Guid.NewGuid(),
                Name = "Test",
                Price = 150,
                Quantity = 78,
                CreatedDate = DateTime.Now,
            });
        }
    }
}
