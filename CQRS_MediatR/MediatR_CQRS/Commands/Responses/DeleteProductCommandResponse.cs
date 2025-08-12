namespace CQRS_MediatR.MediatR_CQRS.Commands.Responses
{
    public class DeleteProductCommandResponse
    {
        public Guid ProductId { get; set; }
        public bool IsSuccess { get; set; }
    }
}
