using ProjectPulse.Core.Services;

namespace ProjectPulse.Worker;

/// <summary>
/// A background service that periodically generates reports.
/// </summary>
public class TimedReportGenerator : BackgroundService
{
    private readonly ILogger<TimedReportGenerator> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private Timer? _timer;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimedReportGenerator"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="scopeFactory">The service scope factory.</param>
    public TimedReportGenerator(ILogger<TimedReportGenerator> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    /// <summary>
    /// Executes the background task.
    /// </summary>
    /// <param name="stoppingToken">The cancellation token.</param>
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Timed Report Generator is starting.");

        _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromHours(24));

        return Task.CompletedTask;
    }

    private async void DoWork(object? state)
    {
        _logger.LogInformation("Timed Report Generator is running at: {time}", DateTimeOffset.Now);

        using var scope = _scopeFactory.CreateScope();
        var reportingService = scope.ServiceProvider.GetRequiredService<IReportingService>();

        await reportingService.GenerateProjectSummaryReport();
    }

    /// <summary>
    /// Stops the background service.
    /// </summary>
    /// <param name="stoppingToken">The cancellation token.</param>
    public override Task StopAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Timed Report Generator is stopping.");

        _timer?.Change(Timeout.Infinite, 0);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Disposes the timer.
    /// </summary>
    public override void Dispose()
    {
        _timer?.Dispose();
        base.Dispose();
    }
}
