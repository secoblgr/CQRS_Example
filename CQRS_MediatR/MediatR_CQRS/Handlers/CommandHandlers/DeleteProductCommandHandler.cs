using CQRS_MediatR.MediatR_CQRS.Commands.Requests;
using CQRS_MediatR.MediatR_CQRS.Commands.Responses;
using CQRS_MediatR.Models;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Handlers.CommandHandlers
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommandRequest, DeleteProductCommandResponse>
    {
        public async Task<DeleteProductCommandResponse> Handle(DeleteProductCommandRequest request, CancellationToken cancellationToken)
        {
            var product = AppDBContext.ProductList.FirstOrDefault(p => p.Id == request.ProdutcId);
            if (product != null)
            {
                AppDBContext.ProductList.Remove(product);
            }

            return new DeleteProductCommandResponse()
            {
                IsSuccess = true,
                ProductId = request.ProdutcId,
            };
        }
    }
}
