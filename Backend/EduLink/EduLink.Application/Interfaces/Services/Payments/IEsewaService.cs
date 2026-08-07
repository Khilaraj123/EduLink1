using EduLink.Application.DTOs.Payment;

namespace EduLink.Application.Interfaces.Services.Payments
{
    public interface IEsewaService
    {
        Task<string> CreatePaymentUrlAsync(
            CheckoutDto checkout,
            CancellationToken cancellationToken = default);

        Task<bool> VerifyPaymentAsync(
            string transactionId,
            CancellationToken cancellationToken = default);

        Task RefundAsync(
            string transactionId,
            decimal amount,
            CancellationToken cancellationToken = default);
    }
}
