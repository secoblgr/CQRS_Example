using CQRS_MediatR.MediatR_CQRS.Queries.Requests;
using CQRS_MediatR.MediatR_CQRS.Queries.Responses;
using CQRS_MediatR.Models;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Handlers.QueryHandlers
{
    public class UpdateProductQueryHandler : IRequestHandler<UpdateProductQueryRequest, UpdateProductQueryResponse>
    {
        public async Task<UpdateProductQueryResponse> Handle(UpdateProductQueryRequest request, CancellationToken cancellationToken)
        {
            var product = AppDBContext.ProductList.FirstOrDefault(p => p.Id == request.ProductId);

            return new UpdateProductQueryResponse
            {
                Id = product.Id,
                Name = product.Name,
                CreatedDate = product.CreatedDate,
                Price = product.Price,
                Quantity = product.Quantity,
            };
        }
    }
}
