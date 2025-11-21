using Application_Layer.Features.Product.Commands;
using Application_Layer.Features.Product.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("mediator")]

        public async Task<IActionResult> GetProducts(CancellationToken cancellationToken) {

        //CancellationToken: Hum use karte hai taki if ye mthod bht time le rahi ho and user dusre link ya refresh karde 
        //        to cancellation token use pause karde apne aap

          var result= await _mediator.Send(new GetAllProductQuery(), cancellationToken);
            return Ok(result);

        }


        [HttpPost("AddProduct")]

        public async Task<IActionResult> AddProducts(CreateProductCommand createProductCommand, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(createProductCommand , cancellationToken);
            return Ok(result);
        }


        [HttpPut("UpdateProduct")]

        public async Task<IActionResult> UpdateProducts(CreateProductCommand createProductCommand, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(createProductCommand, cancellationToken);
            return Ok(result);
        }




    }
}
