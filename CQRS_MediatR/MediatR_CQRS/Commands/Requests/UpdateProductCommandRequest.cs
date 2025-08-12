using CQRS_MediatR.MediatR_CQRS.Commands.Responses;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Commands.Requests
{
    public class UpdateProductCommandRequest : IRequest<UpdateProductCommandResponse>
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
