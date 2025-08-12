namespace CQRS_Example.Manual_CQRS.Commands.Responses
{
    public class DeleteProductCommandResponse
    {
        public Guid ProductId { get; set; }
        public bool IsSuccess { get; set; }
    }
}
