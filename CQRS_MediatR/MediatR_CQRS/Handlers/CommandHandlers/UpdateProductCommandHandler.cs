using CQRS_MediatR.MediatR_CQRS.Commands.Requests;
using CQRS_MediatR.MediatR_CQRS.Commands.Responses;
using CQRS_MediatR.Models;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Handlers.CommandHandlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommandRequest, UpdateProductCommandResponse>
    {
        public async Task<UpdateProductCommandResponse> Handle(UpdateProductCommandRequest request, CancellationToken cancellationToken)
        {
            var products = AppDBContext.ProductList.FirstOrDefault(p => p.Id == request.ProductId);

            if (products != null)
            {
                products.Name = request.Name;
                products.Price = request.Price;
                products.Quantity = request.Quantity;
            }
         
            return new UpdateProductCommandResponse
            {
                IsSuccess = true,
                ProductId = request.ProductId,
            };

        }
    }
}
