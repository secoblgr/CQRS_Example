using CQRS_MediatR.MediatR_CQRS.Commands.Requests;
using CQRS_MediatR.MediatR_CQRS.Queries.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRS_MediatR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] GetAllProductQueryRequest request)
        {
            return Ok(mediator.Send(request));
        }

        [HttpGet("{ProductId}")]
        public IActionResult GetById([FromRoute] GetByIdProductQueryRequest request)
        {
            return Ok(mediator.Send(request));
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateProductCommandRequest request)
        {
            return Ok(mediator.Send(request));
        }

        [HttpDelete("{ProdutcId}")]
        public IActionResult Delete([FromRoute] DeleteProductCommandRequest request)
        {
            return Ok(mediator.Send(request));
        }
        [HttpPut]
        public IActionResult Update([FromBody] UpdateProductCommandRequest request)
        {
            return Ok(mediator.Send(request));
        }
    }
}
