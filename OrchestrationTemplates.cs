using DurableTask.Core;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

public class OrchestrationTemplate
{
    [JsonProperty("orchestrationName")]
    public string OrchestrationName { get; set; }

    [JsonProperty("version")]
    public string Version { get; set; }

    [JsonProperty("steps")]
    public List<WorkflowStep> Steps { get; set; }
}

public class WorkflowStep
{
    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("input")]
    public Dictionary<string, object> Input { get; set; }

    [JsonProperty("retryOptions")]
    public RetryOptionsJson RetryOptions { get; set; }

    [JsonProperty("failureHandling")]
    public FailureHandling FailureHandling { get; set; }

    [JsonProperty("eventName")]
    public string EventName { get; set; }

    [JsonProperty("timeout")]
    public string Timeout { get; set; }

    [JsonProperty("newInput")]
    public object NewInput { get; set; } // Changed from JsonElement? to object
}

public class RetryOptionsJson
{
    [JsonProperty("maxAttempts")]
    public int MaxAttempts { get; set; }

    [JsonProperty("firstRetryInterval")]
    public string FirstRetryInterval { get; set; }

    [JsonProperty("backoffCoefficient")]
    public double BackoffCoefficient { get; set; } = 1.0;
}

public class FailureHandling
{
    [JsonProperty("onFailure")]
    public string OnFailure { get; set; }

    [JsonProperty("maxRetries")]
    public int MaxRetries { get; set; }

    [JsonProperty("onExceed")]
    public string OnExceed { get; set; }
}

public class JsonDrivenOrchestration_3_1_0 : TaskOrchestration<object, OrchestrationTemplate>
{
    public override async Task<object> RunTask(OrchestrationContext context, OrchestrationTemplate template)
    {
        Console.WriteLine($"[Orchestration Start] Running JsonDrivenOrchestration_3_1_0 v{template.Version}");

        foreach (var step in template.Steps)
        {
           // Console.WriteLine($"[Step] Processing '{step.Name}' of type '{step.Type}'");

            try
            {
                var preparedInput = step.Input ?? new Dictionary<string, object>();
                //Console.WriteLine($"[Step Input] Input for '{step.Name}': {Newtonsoft.Json.JsonConvert.SerializeObject(preparedInput)}");

                switch (step.Type)
                {
                    case "CallActivity":
                      //  Console.WriteLine($"[CallActivity] Scheduling activity '{step.Name}'");
                        var result = await context.ScheduleTask<string>(GetActivityType(step.Name), preparedInput);
                      //  Console.WriteLine($"[CallActivity] Completed activity '{step.Name}', result: {result}");
                        break;

                    case "CallActivityWithRetry":
                        int attempts = step.RetryOptions?.MaxAttempts ?? 1;
                        TimeSpan interval = step.RetryOptions != null
                            ? TimeSpan.Parse(step.RetryOptions.FirstRetryInterval)
                            : TimeSpan.FromSeconds(2);

                        Exception lastError = null;
                        for (int attempt = 1; attempt <= attempts; attempt++)
                        {
                            try
                            {
                               // Console.WriteLine($"[Retry] Attempt {attempt} for activity '{step.Name}'");
                                var retryResult = await context.ScheduleTask<string>(GetActivityType(step.Name), preparedInput);
                              //  Console.WriteLine($"[Retry] Succeeded on attempt {attempt} for '{step.Name}', result: {retryResult}");
                                lastError = null;
                                break;
                            }
                            catch (Exception ex)
                            {
                                lastError = ex;
                              //  Console.WriteLine($"[Retry] Failed attempt {attempt} for '{step.Name}': {ex.Message}");
                                if (attempt < attempts)
                                {
                                    await context.CreateTimer(context.CurrentUtcDateTime.Add(interval), CancellationToken.None);
                                    interval = TimeSpan.FromMilliseconds(interval.TotalMilliseconds * (step.RetryOptions?.BackoffCoefficient ?? 1.0));
                                }
                            }
                        }

                        if (lastError != null)
                        {
                            string onFailure = step.FailureHandling?.OnFailure?.ToLowerInvariant() ?? "fail";
                            if (onFailure == "continue")
                            {
                               // Console.WriteLine($"[Continue] Ignoring failure on step '{step.Name}': {lastError.Message}");
                            }
                            else
                            {
                              //  Console.WriteLine($"[Fail] Failing orchestration at step '{step.Name}': {lastError.Message}");
                                throw lastError;
                            }
                        }
                        break;

                    default:
                        throw new NotSupportedException($"Step type '{step.Type}' is not supported");
                }

                //Console.WriteLine($"[Step] Successfully completed step '{step.Name}'");
            }
            catch (Exception ex) when (step.FailureHandling?.OnFailure?.ToLowerInvariant() == "continue")
            {//
               // Console.WriteLine($"[Continue] Continuing despite error in step '{step.Name}': {ex.Message}");
            }
        }

        Console.WriteLine($"[Orchestration End] Completed Orchestration instance with ID : {context.OrchestrationInstance.InstanceId}");
        return "Orchestration completed successfully";
    }

    private Type GetActivityType(string name) => name switch
    {
        "ProcessOrderActivity" => typeof(ProcessOrderActivity),
        "SendNotificationActivity" => typeof(SendNotificationActivity),
        "CompensateActivity" => typeof(CompensateActivity),
        _ => throw new ArgumentException($"Unknown activity name: {name}")
    };
}

public class JsonDrivenOrchestration_3_2_0 : TaskOrchestration<object, OrchestrationTemplate>
{
    public override async Task<object> RunTask(OrchestrationContext context, OrchestrationTemplate template)
    {
        Console.WriteLine($"[Orchestration Start] Running JsonDrivenOrchestration_3_2_0 v{template.Version}");

        foreach (var step in template.Steps)
        {
           // Console.WriteLine($"[Step] Processing '{step.Name}' of type '{step.Type}'");

            try
            {
                var preparedInput = step.Input ?? new Dictionary<string, object>();
                //Console.WriteLine($"[Step Input] Input for '{step.Name}': {Newtonsoft.Json.JsonConvert.SerializeObject(preparedInput)}");

                switch (step.Type)
                {
                    case "CallActivity":
                      //  Console.WriteLine($"[CallActivity] Scheduling activity '{step.Name}'");
                        var result = await context.ScheduleTask<string>(GetActivityType(step.Name), preparedInput);
                      //  Console.WriteLine($"[CallActivity] Completed activity '{step.Name}', result: {result}");
                        break;

                    case "CallActivityWithRetry":
                        int attempts = step.RetryOptions?.MaxAttempts ?? 1;
                        TimeSpan interval = step.RetryOptions != null
                            ? TimeSpan.Parse(step.RetryOptions.FirstRetryInterval)
                            : TimeSpan.FromSeconds(2);

                        Exception lastError = null;
                        for (int attempt = 1; attempt <= attempts; attempt++)
                        {
                            try
                            {
                               // Console.WriteLine($"[Retry] Attempt {attempt} for activity '{step.Name}'");
                                var retryResult = await context.ScheduleTask<string>(GetActivityType(step.Name), preparedInput);
                              //  Console.WriteLine($"[Retry] Succeeded on attempt {attempt} for '{step.Name}', result: {retryResult}");
                                lastError = null;
                                break;
                            }
                            catch (Exception ex)
                            {
                                lastError = ex;
                              //  Console.WriteLine($"[Retry] Failed attempt {attempt} for '{step.Name}': {ex.Message}");
                                if (attempt < attempts)
                                {
                                    await context.CreateTimer(context.CurrentUtcDateTime.Add(interval), CancellationToken.None);
                                    interval = TimeSpan.FromMilliseconds(interval.TotalMilliseconds * (step.RetryOptions?.BackoffCoefficient ?? 1.0));
                                }
                            }
                        }

                        if (lastError != null)
                        {
                            string onFailure = step.FailureHandling?.OnFailure?.ToLowerInvariant() ?? "fail";
                            if (onFailure == "continue")
                            {
                               // Console.WriteLine($"[Continue] Ignoring failure on step '{step.Name}': {lastError.Message}");
                            }
                            else
                            {
                              //  Console.WriteLine($"[Fail] Failing orchestration at step '{step.Name}': {lastError.Message}");
                                throw lastError;
                            }
                        }
                        break;

                    default:
                        throw new NotSupportedException($"Step type '{step.Type}' is not supported");
                }

                //Console.WriteLine($"[Step] Successfully completed step '{step.Name}'");
            }
            catch (Exception ex) when (step.FailureHandling?.OnFailure?.ToLowerInvariant() == "continue")
            {//
               // Console.WriteLine($"[Continue] Continuing despite error in step '{step.Name}': {ex.Message}");
            }
        }

        Console.WriteLine($"[Orchestration End] Completed Orchestration instance with ID : {context.OrchestrationInstance.InstanceId}");
        return "Orchestration completed successfully";
    }

    private Type GetActivityType(string name) => name switch
    {
        "ProcessOrderActivity" => typeof(ProcessOrderActivity),
        "SendNotificationActivity" => typeof(SendNotificationActivity),
        "CompensateActivity" => typeof(CompensateActivity),
        _ => throw new ArgumentException($"Unknown activity name: {name}")
    };
}

