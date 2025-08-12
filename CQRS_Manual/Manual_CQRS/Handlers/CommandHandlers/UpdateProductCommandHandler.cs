using CQRS_Example.Models;
using CQRS_Manual.Manual_CQRS.Commands.Requests;
using CQRS_Manual.Manual_CQRS.Commands.Responses;

namespace CQRS_Manual.Manual_CQRS.Handlers.CommandHandlers
{
    public class UpdateProductCommandHandler
    {
        public UpdateProductCommandResponse UpdateProduct(UpdateProductCommandRequest request)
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
