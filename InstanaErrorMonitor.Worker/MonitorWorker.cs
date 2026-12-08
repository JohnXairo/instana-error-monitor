using InstanaErrorMonitor.Shared.Services;

namespace InstanaErrorMonitor.Worker;

public class MonitorWorker : BackgroundService
{
    private readonly ILogger<MonitorWorker> _logger;
    private readonly DatabaseService        _db;
    private readonly InstanaService         _instana;
    private readonly TimeSpan               _interval;

    public MonitorWorker(
        ILogger<MonitorWorker> logger,
        DatabaseService db,
        InstanaService instana,
        IConfiguration config)
    {
        _logger   = logger;
        _db       = db;
        _instana  = instana;
        _interval = TimeSpan.FromSeconds(config.GetValue<int>("Worker:IntervalSeconds", 30));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("InstanaErrorMonitor Worker started. Interval: {Interval}s", _interval.TotalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunCycleAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error in monitor cycle.");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }

    private async Task RunCycleAsync()
    {
        var errors   = await _db.GetByStatusAsync("ERR");
        var warnings = await _db.GetByStatusAsync("NA");
        var toSend   = errors.Concat(warnings).ToList();

        if (toSend.Count == 0)
        {
            _logger.LogDebug("No ERR/NA records found.");
            return;
        }

        int sent = 0;
        foreach (var record in toSend)
        {
            bool ok = await _instana.SendEventAsync(record);
            if (ok)
            {
                sent++;
                _logger.LogInformation("Sent [{Status}] {Code} - {Desc}",
                    record.EstadoBa, record.CodigoBanco, record.Descripcion[..Math.Min(50, record.Descripcion.Length)]);
            }
            else
            {
                _logger.LogWarning("Failed to send [{Status}] {Code} to Instana.",
                    record.EstadoBa, record.CodigoBanco);
            }
        }

        _logger.LogInformation("Cycle done: {Sent}/{Total} events sent.", sent, toSend.Count);
    }
}
