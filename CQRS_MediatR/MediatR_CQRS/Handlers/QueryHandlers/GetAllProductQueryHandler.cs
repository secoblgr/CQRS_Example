using CQRS_MediatR.MediatR_CQRS.Queries.Requests;
using CQRS_MediatR.MediatR_CQRS.Queries.Responses;
using CQRS_MediatR.Models;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Handlers.QueryHandlers
{
    public class GetAllProductQueryHandler : IRequestHandler<GetAllProductQueryRequest, List<GetAllProductQueryResponse>>
    {
        public async Task<List<GetAllProductQueryResponse>> Handle(GetAllProductQueryRequest request, CancellationToken cancellationToken)
        {
            return AppDBContext.ProductList.Select(p => new GetAllProductQueryResponse
            {
                Id = p.Id,
                CreatedDate = p.CreatedDate,
                Name = p.Name,
                Price = p.Price,
                Quantity = p.Quantity,
            }).ToList();
        }
    }
}
