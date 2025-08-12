namespace CQRS_Example.Manual_CQRS.Commands.Responses
{
    public class CreateProdutcCommandResponse
    {
        public Guid ProductId { get; set; }
        public bool IsSuccess { get; set; }
    }
}
