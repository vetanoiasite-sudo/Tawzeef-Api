using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.CommercialAds;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Infrastructure.BackgroundJobs;

/// <summary>Mirrors JobAdvertisementExpiryService exactly, for CommercialAds instead of
/// JobAdvertisements — Published -> Expired, polling every 5 minutes.</summary>
public class CommercialAdExpiryService(
    IServiceScopeFactory scopeFactory,
    ILogger<CommercialAdExpiryService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        await ExpireDueAdsAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            await ExpireDueAdsAsync(stoppingToken);
        }
    }

    private async Task ExpireDueAdsAsync(CancellationToken ct)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var now = DateTime.UtcNow;
            var dueAds = await uow.Repository<CommercialAd>().ListAsync(
                // Paused ads too (2026-12-03): pausing never extends the paid period, and a paused ad
                // past its end used to stay "Paused" forever.
                a => (a.Status == CommercialAdStatus.Published || a.Status == CommercialAdStatus.Paused)
                    && a.ExpiresAt != null && a.ExpiresAt <= now, ct: ct);

            if (dueAds.Count == 0) return;

            foreach (var ad in dueAds)
            {
                ad.Status = CommercialAdStatus.Expired;
                uow.Repository<CommercialAd>().Update(ad);
            }

            await uow.SaveChangesAsync(ct);
            logger.LogInformation("Expired {Count} commercial ad(s) past their ExpiresAt.", dueAds.Count);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Shutting down — not an error.
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Commercial ad expiry tick failed — will retry on the next interval.");
        }
    }
}
