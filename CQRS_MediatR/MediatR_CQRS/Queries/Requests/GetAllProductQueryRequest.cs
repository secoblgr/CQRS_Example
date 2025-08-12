using CQRS_MediatR.MediatR_CQRS.Queries.Responses;
using MediatR;

namespace CQRS_MediatR.MediatR_CQRS.Queries.Requests
{
    public class GetAllProductQueryRequest : IRequest<List<GetAllProductQueryResponse>>
    {
    }
}
