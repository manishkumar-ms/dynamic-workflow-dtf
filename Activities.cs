using DurableTask.Core;
using System;
using System.Collections.Generic;

public class ProcessOrderActivity : TaskActivity<Dictionary<string, object>, string>
{
    protected override string Execute(TaskContext context, Dictionary<string, object> input)
    {
        if (input.ContainsKey("fail") && (bool)input["fail"])
            throw new Exception("Simulated failure");
        return $"Processed order {input["orderId"]}";
    }
}

public class SendNotificationActivity : TaskActivity<Dictionary<string, object>, string>
{
    protected override string Execute(TaskContext context, Dictionary<string, object> input)
    {
      //  Console.WriteLine($"Notification sent: {input["message"]}");
        return "Notification sent";
    }
}

public class CompensateActivity : TaskActivity<object, string>
{
    protected override string Execute(TaskContext context, object input)
    {
      //  Console.WriteLine($"Compensation executed for: {input}");
        return "Compensated";
    }
}
