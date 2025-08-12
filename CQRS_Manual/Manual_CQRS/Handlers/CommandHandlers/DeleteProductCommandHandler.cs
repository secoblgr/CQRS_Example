using CQRS_Example.Manual_CQRS.Commands.Requests;
using CQRS_Example.Manual_CQRS.Commands.Responses;
using CQRS_Example.Models;

namespace CQRS_Example.Manual_CQRS.Handlers.CommandHandlers
{
    public class DeleteProductCommandHandler
    {
        public DeleteProductCommandResponse DeleteProduct(DeleteProductCommandRequest request)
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
