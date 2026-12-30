using EduLink.Application.DTOs.Payment;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Payments;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Payments.Aggregates;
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
        private readonly ICourseRepository _courseRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(
            IStripeService stripeService,
            IKhaltiService khaltiService,
            IEsewaService esewaService,
            ICourseRepository courseRepository,
            IPaymentRepository paymentRepository,
            ICurrentUserService currentUserService,
            IUnitOfWork unitOfWork,
            ILogger<PaymentsController> logger)
        {
            _stripeService = stripeService;
            _khaltiService = khaltiService;
            _esewaService = esewaService;
            _courseRepository = courseRepository;
            _paymentRepository = paymentRepository;
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public sealed record DemoPaymentRequest(Guid CourseId, string Method = "stripe");

        [HttpPost("demo/complete")]
        public async Task<ActionResult<object>> CompleteDemoPaymentAsync(
            [FromBody] DemoPaymentRequest request,
            CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            var course = await _courseRepository.GetByIdAsync(request.CourseId, cancellationToken);
            if (course is null)
                return NotFound(new { success = false, message = "Course not found." });

            var method = string.IsNullOrWhiteSpace(request.Method)
                ? "stripe"
                : request.Method.Trim().ToLowerInvariant();
            var transactionId = $"DEMO-{method.ToUpperInvariant()}-{Guid.NewGuid():N}"[..24];

            Guid paymentId = Guid.Empty;
            if (course.Price.Amount > 0)
            {
                var payment = new Payment(userId, course.Id, course.Price, transactionId);
                payment.Complete();
                await _paymentRepository.AddAsync(payment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                paymentId = payment.Id;
            }

            _logger.LogInformation(
                "Demo payment completed ({Method}, tx={TransactionId}, payment={PaymentId}) for user {UserId} and course {CourseId}",
                method, transactionId, paymentId, userId, course.Id);

            return Ok(new
            {
                success = true,
                paymentId,
                transactionId,
                method,
                amount = course.Price.Amount,
                currency = course.Price.Currency
            });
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
