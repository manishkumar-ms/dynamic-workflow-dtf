using DurableTask.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace DurableTaskJsonMicroservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrchestrationController : ControllerBase
    {
        private readonly TaskHubClient _client;

        public OrchestrationController(TaskHubClient client)
        {
            _client = client;
        }

        [HttpPost("orchestrate")]
        public async Task<ActionResult> Orchestrate([FromBody] OrchestrationRequest request)
        {
            if (request == null || request.Workflow == null)
            {
                return BadRequest("Workflow is required");
            }

            string instanceId = Guid.NewGuid().ToString();

            var orchestrationVersionMap = new System.Collections.Generic.Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
            {
                { "3.1.0", typeof(JsonDrivenOrchestration_3_1_0) },
                { "3.2.0", typeof(JsonDrivenOrchestration_3_2_0) } // Assuming this class exists
            };

            string version = request.Workflow.Version ?? "3.1.0";

            if (!orchestrationVersionMap.TryGetValue(version, out Type orchestrationType))
            {
                return BadRequest($"Unsupported orchestration version: {version}");
            }

            try
            {
                var instance = await _client.CreateOrchestrationInstanceAsync(
                    orchestrationType,
                    instanceId,
                    request.Workflow);

                return Ok(new { InstanceId = instance.InstanceId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating orchestration instance: {ex.Message}");
            }
        }

        [HttpGet("status/{instanceId}")]
        public async Task<ActionResult> GetStatus(string instanceId)
        {
            if (string.IsNullOrEmpty(instanceId))
            {
                return BadRequest("InstanceId is required");
            }

            try
            {
                var status = await _client.GetOrchestrationStateAsync(instanceId);
                if (status == null)
                {
                    return NotFound($"No orchestration found with InstanceId: {instanceId}");
                }

                return Ok(new
                {
                    status.OrchestrationInstance.InstanceId,
                    status.OrchestrationStatus,
                    status.CreatedTime,
                    status.LastUpdatedTime,
                    status.Output
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving orchestration status: {ex.Message}");
            }
        }
        [Microsoft.AspNetCore.Mvc.HttpPost("restartasnew/{instanceId}")]
        public async Task<Microsoft.AspNetCore.Mvc.ActionResult> RestartAsNew([Microsoft.AspNetCore.Mvc.FromRoute] string instanceId, [Microsoft.AspNetCore.Mvc.FromBody] OrchestrationTemplate workflow)
        {
            if (string.IsNullOrEmpty(instanceId) || workflow == null)
            {
                return BadRequest("InstanceId and workflow are required");
            }

            try
            {
                await _client.CreateOrchestrationInstanceAsync(typeof(JsonDrivenOrchestration_3_1_0), instanceId, workflow);
                return Ok($"Orchestration {instanceId} restarted as new.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error restarting orchestration as new: {ex.Message}");
            }
        }
    }
    public class OrchestrationRequest
    {
        public OrchestrationTemplate Workflow { get; set; }
        public object Input { get; set; }
    }



   
}
