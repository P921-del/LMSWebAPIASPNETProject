using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Dtos.Cart;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FCILibararyManagementSystemReactApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StripePaymentController : ControllerBase
    {

        private readonly IAuthService _authService;
        public StripePaymentController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost]
        [Route("create-checkout-session")]
        public async Task<IActionResult> CreateOnlineOrder([FromBody] CartDto[] cart, [FromQuery] string customarToken)
        {

            // Check model validation
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .Select(ms => new {
                        Field = ms.Key,
                        Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    });

                return BadRequest(new { Message = "Validation failed!.", Errors = errors });
            }

            // Insert into database
           var result = await _authService.CreateOrderAsync(cart, customarToken);

            if (result is null)
                return BadRequest();

            return Ok(new {sessionId = result});
        }
    }
}
