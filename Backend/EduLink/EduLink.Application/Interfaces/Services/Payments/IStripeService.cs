using EduLink.Application.DTOs.Payment;

namespace EduLink.Application.Interfaces.Services.Payments
{
    public interface IStripeService
    {
        Task<string> CreateCheckoutSessionAsync(
            CheckoutDto checkout,
            CancellationToken cancellationToken = default);

        Task<bool> VerifyPaymentAsync(
            string sessionId,
            CancellationToken cancellationToken = default);

        Task CancelSubscriptionAsync(
            string subscriptionId,
            CancellationToken cancellationToken = default);

        Task RefundPaymentAsync(
            string paymentIntentId,
            decimal amount,
            CancellationToken cancellationToken = default);
    }
}
