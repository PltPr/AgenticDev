using AgenticDev.API.Dtos.Tasks;
using AgenticDev.API.Helpers.Mappers;
using AgenticDev.API.Interfaces;
using AgenticDevTeam.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgenticDev.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly IAiTaskService _taskService;
        public TaskController(IAiTaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAiTask(
            [FromBody] CreateAiTaskRequestDto request, CancellationToken cancellationToken = default)
        {
            var result = await _taskService.CreateTaskAsync(
                request.Description,
                request.ProjectPath,cancellationToken);

            return Accepted(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetTaskById(
       Guid id,
       CancellationToken cancellationToken)
        {
            var task = await _taskService.GetTaskByIdAsync(
                id,
                cancellationToken);

            if (task is null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost("{id:guid}/approve")]
        public async Task<IActionResult> ApproveTask(
           Guid id,
           CancellationToken cancellationToken)
        {
            var approved = await _taskService.ApproveTaskAsync(
                id,
                cancellationToken);

            if (!approved)
                return Conflict("Task cannot be approved.");

            return NoContent();
        }
        [HttpPost("{id:guid}/reject")]
        public async Task<IActionResult> RejectTask(
           Guid id,
           CancellationToken cancellationToken)
        {
            var rejected = await _taskService.RejectTaskAsync(
                id,
                cancellationToken);

            if (!rejected)
                return Conflict("Task cannot be rejected.");

            return NoContent();
        }

        [HttpGet("projects")]
        public async Task<IActionResult> GetProjects(
            CancellationToken cancellationToken)
        {
            var projects = await _taskService.GetProjectsAsync(cancellationToken);

            return Ok(projects);
        }
    }
}
