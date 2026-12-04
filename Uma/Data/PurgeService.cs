namespace Uma;

// Runs in the background: at start-up and then every 6 hours, it removes records deleted more than 30 days ago.
public class PurgeService : BackgroundService
{
    private readonly IServiceProvider _services;

    public PurgeService(IServiceProvider services) => _services = services;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                await Logic.PurgeExpired(scope.ServiceProvider.GetRequiredService<UmaDb>());
            }
            catch (Exception)
            {
                // the database may not be ready yet; try again next round
            }

            await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
        }
    }
}