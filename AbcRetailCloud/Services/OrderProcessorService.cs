using Microsoft.Extensions.Hosting;
using AbcRetailCloud.Services;
using Microsoft.Extensions.Logging;

public class OrderProcessorService : BackgroundService
{
    private readonly QueueService _queueService;
    private readonly FileService _fileService;
    private readonly ILogger<OrderProcessorService> _logger;
    private readonly IConfiguration _config;

    public OrderProcessorService(
        QueueService queueService,
        FileService fileService,
        ILogger<OrderProcessorService> logger,
        IConfiguration config)
    {
        _queueService = queueService;
        _fileService = fileService;
        _logger = logger;
        _config = config;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // ✅ Read toggle from appsettings.json
        bool autoProcessEnabled = _config.GetValue<bool>("QueueSettings:EnableAutoProcessing");

        if (!autoProcessEnabled)
        {
            _logger.LogInformation("⚠️ OrderProcessorService disabled by config.");
            return; // Exit without processing
        }

        _logger.LogInformation("✅ OrderProcessorService started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var orders = await _queueService.ReceiveMessagesAsync(1);
                foreach (var orderJson in orders)
                {
                    var logText = $"[AUTO] {DateTime.UtcNow:u} — Processed order from queue: {orderJson}";
                    await _fileService.SaveLogAsync(logText);
                    _logger.LogInformation("Processed order: " + orderJson);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ OrderProcessorService failed.");
            }

            await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
        }
    }
}
