using CQRS_MediatR.MediatR_CQRS.Commands.Responses;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Commands.Requests
{
    public class DeleteProductCommandRequest : IRequest<DeleteProductCommandResponse>
    {
        public Guid ProdutcId { get; set; }
    }
}
