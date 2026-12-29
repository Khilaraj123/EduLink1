using EduLink.Application.DTOs.Payment;
using EduLink.Application.Interfaces.Services.Payments;

namespace EduLink.Infrastructure.Services.Payments
{
    public class EsewaService : IEsewaService
    {
        public Task<string> CreatePaymentUrlAsync(CheckoutDto checkout, CancellationToken cancellationToken = default)
        {
            // Simulate Esewa checkout redirect URL with a mock transaction ID
            var mockTransactionId = $"mock_esewa_tx_{Guid.NewGuid()}";
            var separator = checkout.SuccessUrl.Contains('?') ? "&" : "?";
            var redirectUrl = $"{checkout.SuccessUrl}{separator}transactionId={mockTransactionId}&gateway=esewa";
            return Task.FromResult(redirectUrl);
        }

        public Task<bool> VerifyPaymentAsync(string transactionId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(transactionId))
                return Task.FromResult(false);

            // Auto-verify mock transaction IDs
            return Task.FromResult(transactionId.StartsWith("mock_esewa_tx_", StringComparison.Ordinal));
        }

        public Task RefundAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}
