using CQRS_Example.Manual_CQRS.Commands.Requests;
using CQRS_Example.Manual_CQRS.Handlers.CommandHandlers;
using CQRS_Example.Manual_CQRS.Handlers.QueryHandlers;
using CQRS_Example.Manual_CQRS.Queries.Requests;
using CQRS_Manual.Manual_CQRS.Commands.Requests;
using CQRS_Manual.Manual_CQRS.Handlers.CommandHandlers;
using Microsoft.AspNetCore.Mvc;

namespace CQRS_Example.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(
        CreateProductCommandHandler _createProductCommandHandler,
        GetAllProductQueryHandler _getAllProductQueryHandler,
        GetByIdProductQueryHandler _getByIdProductQueryHandler,
       UpdateProductCommandHandler _updateProductCommandHandler,
        DeleteProductCommandHandler _deleteProductCommandHandler) : ControllerBase

    {

        [HttpGet]
        public IActionResult GetAll([FromQuery] GetAllProductQueryRequest request)
        {
            return Ok(_getAllProductQueryHandler.GetAllProduct(request));
        }

        [HttpGet("{ProductId}")]
        public IActionResult GetById([FromRoute] GetByIdProductQueryRequest request)
        {
            return Ok(_getByIdProductQueryHandler.GetByIdProduct(request));
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateProductCommandRequest request)
        {
            return Ok(_createProductCommandHandler.CreateProduct(request));
        }

        [HttpDelete("{ProdutcId}")]
        public IActionResult Delete([FromRoute] DeleteProductCommandRequest request)
        {
            return Ok(_deleteProductCommandHandler.DeleteProduct(request));
        }

        [HttpPut]
        public IActionResult Update([FromBody] UpdateProductCommandRequest request)
        {
            return Ok(_updateProductCommandHandler.UpdateProduct(request));
        }
    }
}
