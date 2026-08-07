using EduLink.Application.DTOs.Payment;
using EduLink.Application.Interfaces.Services.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Payments
{
    [Route("api/payments")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IStripeService _stripeService;
        private readonly IKhaltiService _khaltiService;
        private readonly IEsewaService _esewaService;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(
            IStripeService stripeService,
            IKhaltiService khaltiService,
            IEsewaService esewaService,
            ILogger<PaymentsController> logger)
        {
            _stripeService = stripeService;
            _khaltiService = khaltiService;
            _esewaService = esewaService;
            _logger = logger;
        }

        [HttpPost("checkout/stripe")]
        public async Task<ActionResult<object>> CreateStripeCheckoutAsync(
            [FromBody] CheckoutDto request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var redirectUrl = await _stripeService.CreateCheckoutSessionAsync(request, cancellationToken);
                return Ok(new { success = true, redirectUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Stripe checkout session");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("checkout/khalti")]
        public async Task<ActionResult<object>> CreateKhaltiCheckoutAsync(
            [FromBody] CheckoutDto request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var redirectUrl = await _khaltiService.InitiatePaymentAsync(request, cancellationToken);
                return Ok(new { success = true, redirectUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initiate Khalti payment");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("checkout/esewa")]
        public async Task<ActionResult<object>> CreateEsewaCheckoutAsync(
            [FromBody] CheckoutDto request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var redirectUrl = await _esewaService.CreatePaymentUrlAsync(request, cancellationToken);
                return Ok(new { success = true, redirectUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Esewa payment URL");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("verify/stripe")]
        [AllowAnonymous]
        public async Task<ActionResult<object>> VerifyStripePaymentAsync(
            [FromQuery] string sessionId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var isVerified = await _stripeService.VerifyPaymentAsync(sessionId, cancellationToken);
                return Ok(new { success = isVerified, message = isVerified ? "Payment verified successfully" : "Payment verification failed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to verify Stripe payment");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("verify/khalti")]
        [AllowAnonymous]
        public async Task<ActionResult<object>> VerifyKhaltiPaymentAsync(
            [FromQuery] string pidx,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var isVerified = await _khaltiService.VerifyPaymentAsync(pidx, cancellationToken);
                return Ok(new { success = isVerified, message = isVerified ? "Payment verified successfully" : "Payment verification failed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to verify Khalti payment");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("verify/esewa")]
        [AllowAnonymous]
        public async Task<ActionResult<object>> VerifyEsewaPaymentAsync(
            [FromQuery] string transactionId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var isVerified = await _esewaService.VerifyPaymentAsync(transactionId, cancellationToken);
                return Ok(new { success = isVerified, message = isVerified ? "Payment verified successfully" : "Payment verification failed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to verify Esewa payment");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
