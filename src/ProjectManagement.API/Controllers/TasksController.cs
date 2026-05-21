using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.API.Controllers;

[Route("api/projects/{projectId}/tasks/[action]")]
public class TasksController(ITaskService taskService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetByProject(Guid projectId)
    {
        var result = await taskService.GetByProjectAsync(projectId, CurrentUserId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid projectId, [FromBody] CreateTaskRequest request)
    {
        var result = await taskService.CreateAsync(projectId, request, CurrentUserId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{taskId}/status")]
    public async Task<IActionResult> UpdateStatus(Guid projectId, Guid taskId, [FromBody] UpdateTaskStatusRequest request)
    {
        var result = await taskService.UpdateStatusAsync(taskId, request, CurrentUserId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{taskId}")]
    public async Task<IActionResult> Delete(Guid projectId, Guid taskId)
    {
        var result = await taskService.DeleteAsync(taskId, CurrentUserId);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
