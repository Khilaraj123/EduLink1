using EduLink.Application.DTOs.Payment;
using EduLink.Application.Interfaces.Services.Payments;

namespace EduLink.Infrastructure.Services.Payments
{
    public class KhaltiService : IKhaltiService
    {
        public Task<string> InitiatePaymentAsync(CheckoutDto checkout, CancellationToken cancellationToken = default)
        {
            // Simulate Khalti checkout redirect URL with a mock pidx
            var mockPidx = $"mock_khalti_pidx_{Guid.NewGuid()}";
            var redirectUrl = $"{checkout.SuccessUrl}?pidx={mockPidx}&gateway=khalti";
            return Task.FromResult(redirectUrl);
        }

        public Task<bool> VerifyPaymentAsync(string pidx, CancellationToken cancellationToken = default)
        {
            // Auto-verify mock pidx
            return Task.FromResult(pidx.StartsWith("mock_khalti_pidx_"));
        }

        public Task RefundAsync(string pidx, decimal amount, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}
