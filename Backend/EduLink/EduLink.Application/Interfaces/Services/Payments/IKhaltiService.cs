using EduLink.Application.DTOs.Payment;

namespace EduLink.Application.Interfaces.Services.Payments
{
    public interface IKhaltiService
    {
        Task<string> InitiatePaymentAsync(
            CheckoutDto checkout,
            CancellationToken cancellationToken = default);

        Task<bool> VerifyPaymentAsync(
            string pidx,
            CancellationToken cancellationToken = default);

        Task RefundAsync(
            string pidx,
            decimal amount,
            CancellationToken cancellationToken = default);
    }
}
