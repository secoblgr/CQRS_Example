namespace CQRS_Manual.Manual_CQRS.Commands.Requests
{
    public class UpdateProductCommandRequest
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
