using CQRS_MediatR.MediatR_CQRS.Queries.Responses;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Queries.Requests
{
    public class GetByIdProductQueryRequest : IRequest<GetByIdProductQueryResponse>
    {
        public Guid ProductId { get; set; }
    }
}
