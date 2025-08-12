using CQRS_Example.Manual_CQRS.Queries.Requests;
using CQRS_Example.Manual_CQRS.Queries.Responses;
using CQRS_Example.Models;

namespace CQRS_Example.Manual_CQRS.Handlers.QueryHandlers
{
    public class GetAllProductQueryHandler
    {
        public List<GetAllProductQueryResponse> GetAllProduct(GetAllProductQueryRequest request)
        {
            return AppDBContext.ProductList.Select(p => new GetAllProductQueryResponse
            {
                Id = p.Id,
                Price = p.Price,
                Name = p.Name,
                Quantity = p.Quantity,
                CreatedDate = p.CreatedDate,
            }).ToList();
        }
    }
}
