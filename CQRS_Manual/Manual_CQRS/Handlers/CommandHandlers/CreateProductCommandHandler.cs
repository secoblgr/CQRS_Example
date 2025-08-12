using CQRS_Example.Manual_CQRS.Commands.Requests;
using CQRS_Example.Manual_CQRS.Commands.Responses;
using CQRS_Example.Models;

namespace CQRS_Example.Manual_CQRS.Handlers.CommandHandlers
{
    public class CreateProductCommandHandler
    {
        public CreateProdutcCommandResponse CreateProduct(CreateProductCommandRequest request)
        {
            var id = Guid.NewGuid();
            AppDBContext.ProductList.Add(new()
            {
                Id = id,
                Name = request.Name,
                Price = request.Price,
                Quantity = request.Quantity,
                CreatedDate = DateTime.Now,
            });

            return new CreateProdutcCommandResponse
            {
                ProductId = id,
                IsSuccess = true
            };
        }
    }
}
