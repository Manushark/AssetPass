using AssetPass.Application.Interfaces;

namespace AssetPass.Infrastructure.Services;

public sealed class MockPaymentGatewayService : IPaymentGatewayService
{
    public Task<CheckoutSessionResult> CreateCheckoutSessionAsync(
        Guid tenantId,
        Guid planId,
        decimal amount,
        string currency,
        CancellationToken ct = default)
    {
        var sessionId = $"mock_chk_{Guid.NewGuid():N}";
        return Task.FromResult(new CheckoutSessionResult
        {
            Success = true,
            SessionId = sessionId,
            CheckoutUrl = $"/subscriptions?session={sessionId}&status=success"
        });
    }

    public Task<bool> CancelExternalSubscriptionAsync(Guid tenantId, CancellationToken ct = default)
        => Task.FromResult(true);
}
