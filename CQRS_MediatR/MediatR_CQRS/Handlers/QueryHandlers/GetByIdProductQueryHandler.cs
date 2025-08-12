using CQRS_MediatR.MediatR_CQRS.Queries.Requests;
using CQRS_MediatR.MediatR_CQRS.Queries.Responses;
using CQRS_MediatR.Models;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Handlers.QueryHandlers
{
    public class GetByIdProductQueryHandler : IRequestHandler<GetByIdProductQueryRequest, GetByIdProductQueryResponse>
    {
        public async Task<GetByIdProductQueryResponse> Handle(GetByIdProductQueryRequest request, CancellationToken cancellationToken)
        {
            var product = AppDBContext.ProductList.FirstOrDefault(p => p.Id == request.ProductId);

            return new GetByIdProductQueryResponse
            {
                Id = product.Id,
                CreatedDate = product.CreatedDate,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
            };
        }
    }
}
