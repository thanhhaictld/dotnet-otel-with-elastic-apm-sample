using System.Diagnostics;

namespace ObservabilityDemo;

public class FireJobBackgroundWorker : BackgroundService
{
    private static readonly ActivitySource ActivitySource = new("ObservabilityDemo.FireJobWorker");
    private readonly ILogger<FireJobBackgroundWorker> _logger;
    private readonly Random _random = new();

    public FireJobBackgroundWorker(ILogger<FireJobBackgroundWorker> logger)
    {
        _logger = logger;
        
        // Configure the activity source with proper resource attributes
        Activity.DefaultIdFormat = ActivityIdFormat.W3C;
        Activity.ForceDefaultIdFormat = true;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Fire Job Background Worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcessFireJob(stoppingToken);
            
            // Wait between 5-15 seconds before next job
            var delayMs = _random.Next(5000, 15000);
            await Task.Delay(delayMs, stoppingToken);
        }
    }

    private async Task ProcessFireJob(CancellationToken cancellationToken)
    {
        using var activity = ActivitySource.StartActivity("fire-job-processing");
        
        try
        {
            var jobId = Guid.NewGuid().ToString("N")[..8];
            var jobType = GetRandomJobType();
            
            // These attributes help Elastic APM categorize the transaction properly
            activity?.SetTag("transaction.name", $"fire-job-{jobType}");
            activity?.SetTag("transaction.type", "job");
            activity?.SetTag("service.framework.name", "background-worker");
            activity?.SetTag("span.kind", "internal");
        
            activity?.SetTag("fire.job.id", jobId);
            activity?.SetTag("fire.job.type", jobType);
            activity?.SetTag("fire.job.timestamp", DateTimeOffset.UtcNow.ToString("O"));
            
            _logger.LogInformation("Starting fire job {JobId} of type {JobType}", jobId, jobType);

            // Simulate job processing time
            var processingTime = _random.Next(1000, 5000);
            activity?.SetTag("fire.job.processing_time_ms", processingTime);
            
            await Task.Delay(processingTime, cancellationToken);

            // Simulate different job outcomes
            await SimulateJobExecution(jobId, jobType, activity);
            
            activity?.SetTag("fire.job.status", "completed");
            _logger.LogInformation("Completed fire job {JobId}", jobId);
        }
        catch (Exception ex)
        {
            activity?.SetTag("fire.job.status", "failed");
            activity?.SetTag("fire.job.error", ex.Message);
            _logger.LogError(ex, "Fire job failed");
        }
    }

    private async Task SimulateJobExecution(string jobId, string jobType, Activity? activity)
    {
        switch (jobType)
        {
            case "alert":
                await ProcessAlertJob(jobId, activity);
                break;
            case "notification":
                await ProcessNotificationJob(jobId, activity);
                break;
            case "evacuation":
                await ProcessEvacuationJob(jobId, activity);
                break;
            case "inspection":
                await ProcessInspectionJob(jobId, activity);
                break;
        }
    }

    private async Task ProcessAlertJob(string jobId, Activity? activity)
    {
        using var childActivity = ActivitySource.StartActivity("ProcessAlertJob");
        childActivity?.SetTag("alert.severity", GetRandomSeverity());
        childActivity?.SetTag("alert.zone", $"Zone-{_random.Next(1, 10)}");
        
        _logger.LogInformation("Processing alert for job {JobId}", jobId);
        await Task.Delay(_random.Next(500, 1500));
    }

    private async Task ProcessNotificationJob(string jobId, Activity? activity)
    {
        using var childActivity = ActivitySource.StartActivity("ProcessNotificationJob");
        childActivity?.SetTag("notification.channels", _random.Next(1, 5));
        childActivity?.SetTag("notification.recipients", _random.Next(10, 100));
        
        _logger.LogInformation("Processing notification for job {JobId}", jobId);
        await Task.Delay(_random.Next(800, 2000));
    }

    private async Task ProcessEvacuationJob(string jobId, Activity? activity)
    {
        using var childActivity = ActivitySource.StartActivity("ProcessEvacuationJob");
        childActivity?.SetTag("evacuation.building_count", _random.Next(1, 5));
        childActivity?.SetTag("evacuation.estimated_people", _random.Next(50, 500));
        
        _logger.LogInformation("Processing evacuation for job {JobId}", jobId);
        await Task.Delay(_random.Next(2000, 4000));
    }

    private async Task ProcessInspectionJob(string jobId, Activity? activity)
    {
        using var childActivity = ActivitySource.StartActivity("ProcessInspectionJob");
        childActivity?.SetTag("inspection.equipment_count", _random.Next(5, 20));
        childActivity?.SetTag("inspection.checklist_items", _random.Next(10, 50));
        
        _logger.LogInformation("Processing inspection for job {JobId}", jobId);
        await Task.Delay(_random.Next(1500, 3000));
    }

    private string GetRandomJobType()
    {
        var jobTypes = new[] { "alert", "notification", "evacuation", "inspection" };
        return jobTypes[_random.Next(jobTypes.Length)];
    }

    private string GetRandomSeverity()
    {
        var severities = new[] { "low", "medium", "high", "critical" };
        return severities[_random.Next(severities.Length)];
    }

    public override void Dispose()
    {
        ActivitySource.Dispose();
        base.Dispose();
    }
}
