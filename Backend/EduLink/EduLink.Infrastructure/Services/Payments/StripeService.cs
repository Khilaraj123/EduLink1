using EduLink.Application.DTOs.Payment;
using EduLink.Application.Interfaces.Services.Payments;

namespace EduLink.Infrastructure.Services.Payments
{
    internal class StripeService : IStripeService
    {
        public Task<string> CreateCheckoutSessionAsync(CheckoutDto checkout, CancellationToken cancellationToken = default)
        {
            // Simulate Stripe checkout redirect URL with a mock session ID
            var mockSessionId = $"mock_stripe_session_{Guid.NewGuid()}";
            var separator = checkout.SuccessUrl.Contains('?') ? "&" : "?";
            var redirectUrl = $"{checkout.SuccessUrl}{separator}session_id={mockSessionId}&gateway=stripe";
            return Task.FromResult(redirectUrl);
        }

        public Task<bool> VerifyPaymentAsync(string sessionId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Task.FromResult(false);

            // Auto-verify mock checkout sessions
            return Task.FromResult(sessionId.StartsWith("mock_stripe_session_", StringComparison.Ordinal));
        }

        public Task CancelSubscriptionAsync(string subscriptionId, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task RefundPaymentAsync(string paymentIntentId, decimal amount, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}
