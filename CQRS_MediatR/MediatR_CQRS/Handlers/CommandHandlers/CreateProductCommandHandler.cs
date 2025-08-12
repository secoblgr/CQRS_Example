using CQRS_MediatR.MediatR_CQRS.Commands.Requests;
using CQRS_MediatR.MediatR_CQRS.Commands.Responses;
using CQRS_MediatR.Models;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Handlers.CommandHandlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommandRequest, CreateProdutcCommandResponse>
    {
        public async Task<CreateProdutcCommandResponse> Handle(CreateProductCommandRequest request, CancellationToken cancellationToken)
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
