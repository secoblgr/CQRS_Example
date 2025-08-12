namespace CQRS_MediatR.MediatR_CQRS.Commands.Responses
{
    public class UpdateProductCommandResponse
    {
        public Guid ProductId { get; set; }
        public bool IsSuccess { get; set; }
    }
}
