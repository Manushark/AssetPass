using AssetPass.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AssetPass.Infrastructure.Services;

/// <summary>
/// Periodic background job scheduler that dispatches maintenance and warranty alerts.
/// </summary>
public sealed class AlertNotificationBackgroundService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AlertNotificationBackgroundService> _logger;

    public AlertNotificationBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<AlertNotificationBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Short initial delay so startup migrations/seeding complete first
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dispatcher = scope.ServiceProvider.GetRequiredService<INotificationDispatcherService>();
                var created = await dispatcher.DispatchAllTenantsAlertsAsync(stoppingToken);
                if (created > 0)
                    _logger.LogInformation("Dispatched {Count} alert notifications.", created);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "Alert notification background cycle skipped (database may be offline).");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}
