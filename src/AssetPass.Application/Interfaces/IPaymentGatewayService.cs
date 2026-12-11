namespace AssetPass.Application.Interfaces;

public sealed class CheckoutSessionResult
{
    public bool Success { get; init; }
    public string SessionId { get; init; } = string.Empty;
    public string CheckoutUrl { get; init; } = string.Empty;
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// Prepared payment gateway abstraction (pluggable for Stripe, Azul, CardNet, etc.).
/// </summary>
public interface IPaymentGatewayService
{
    Task<CheckoutSessionResult> CreateCheckoutSessionAsync(
        Guid tenantId,
        Guid planId,
        decimal amount,
        string currency,
        CancellationToken ct = default);

    Task<bool> CancelExternalSubscriptionAsync(Guid tenantId, CancellationToken ct = default);
}
