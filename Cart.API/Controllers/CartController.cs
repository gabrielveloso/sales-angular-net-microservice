using Microsoft.AspNetCore.Mvc;
using MediatR;
using Cart.Application.Carts.CreateCart;
using Cart.Application.Carts.DeleteCart;
using Cart.Application.Carts.AddProductToCart;
using Cart.Application.Carts.RemoveProductFromCart;
using Cart.Application.Carts.FinalizeCart;
using Cart.Application.Carts.GetCart;

namespace Cart.API.Controllers
{
    [ApiController]
    [Route("cart")]
    public class CartController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<CreateCartResult>> CreateCart()
        {
            try
            {

                var command = new CreateCartCommand(Guid.NewGuid());
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{cartId}")]
        public async Task<ActionResult<GetCartResult>> GetCart(Guid cartId)
        {
            try
            {
                var query = new GetCartQuery(cartId);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{cartId}")]
        public async Task<ActionResult<DeleteCartResult>> DeleteCart(Guid cartId)
        {
            try
            {
                var command = new DeleteCartCommand(cartId);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{cartId}/products")]
        public async Task<ActionResult<AddProductToCartResult>> AddProduct(Guid cartId, [FromBody] AddProductRequest request)
        {
            try
            {
                var command = new AddProductToCartCommand(cartId, request.ProductId, request.Quantity);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{cartId}/products/{productId}")]
        public async Task<ActionResult<RemoveProductFromCartResult>> RemoveProduct(Guid cartId, Guid productId)
        {
            try
            {
                var command = new RemoveProductFromCartCommand(cartId, productId);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{cartId}/finalize")]
        public async Task<ActionResult<FinalizeCartResult>> FinalizeCart(Guid cartId)
        {
            try
            {
                var command = new FinalizeCartCommand(cartId);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class AddProductRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}