using DurableTask.Core;
using DurableTask.AzureStorage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;

using DurableTask.Core;
using DurableTask.AzureStorage;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

string storageConnectionString = "YOUR_CONNECTION_STRING";

// Create orchestration service settings
var serviceSettings = new AzureStorageOrchestrationServiceSettings
{
    TaskHubName = "MicroserviceHub21",
    StorageAccountClientProvider = new StorageAccountClientProvider(storageConnectionString)
};

// Create and initialize the TaskHub storage resources
var orchestrationService = new AzureStorageOrchestrationService(serviceSettings);
await orchestrationService.CreateAsync(false);
await Task.Delay(60000);

builder.Services.AddSingleton(orchestrationService);
builder.Services.AddSingleton<TaskHubClient>(new TaskHubClient(orchestrationService));
builder.Services.AddSingleton(new TaskHubWorker(orchestrationService));
builder.Services.AddHostedService<WorkerHostedService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();

public class WorkerHostedService : IHostedService
{
    private readonly TaskHubWorker _worker;

    public WorkerHostedService(TaskHubWorker worker)
    {
        _worker = worker;
    }

    public async Task StartAsync(System.Threading.CancellationToken cancellationToken)
    {
        // Register orchestrations and activities
        _worker.AddTaskOrchestrations(
            typeof(JsonDrivenOrchestration_3_1_0),
            typeof(JsonDrivenOrchestration_3_2_0)
        );
        _worker.AddTaskActivities(
            typeof(ProcessOrderActivity),
            typeof(SendNotificationActivity),
            typeof(CompensateActivity));

        try
        {
            Console.WriteLine("Starting worker...");
            await _worker.StartAsync();
            Console.WriteLine("Worker started successfully.");
            
            Console.WriteLine("Waiting for worker to initialize...");
            await Task.Delay(5000);
            Console.WriteLine("Worker initialization complete.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Worker start failed: {ex.Message}");
            return;
        }

    }

    public async Task StopAsync(System.Threading.CancellationToken cancellationToken)
    {
        await _worker.StopAsync();
    }
}
