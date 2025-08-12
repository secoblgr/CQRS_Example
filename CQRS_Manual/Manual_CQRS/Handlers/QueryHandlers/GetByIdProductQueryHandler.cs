using CQRS_Example.Manual_CQRS.Queries.Requests;
using CQRS_Example.Manual_CQRS.Queries.Responses;
using CQRS_Example.Models;

namespace CQRS_Example.Manual_CQRS.Handlers.QueryHandlers
{
    public class GetByIdProductQueryHandler
    {
        public GetByIdProductQueryResponse GetByIdProduct(GetByIdProductQueryRequest request)
        {
            var product = AppDBContext.ProductList.FirstOrDefault(p => p.Id == request.ProductId);
            return new GetByIdProductQueryResponse 
            {
                Id= product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,    
                CreatedDate = product.CreatedDate,
            };
        }
    }
}
