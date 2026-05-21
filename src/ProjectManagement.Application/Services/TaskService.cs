using ProjectManagement.Application.Common;
using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class TaskService(ITaskRepository taskRepository, IProjectRepository projectRepository) : ITaskService
{
    public async Task<ApiResponse<List<TaskResponse>>> GetByProjectAsync(Guid projectId, Guid userId)
    {
        var project = await projectRepository.GetByIdAsync(projectId, userId);
        if (project == null) return ApiResponse<List<TaskResponse>>.Fail("Project not found.");

        var tasks = await taskRepository.GetByProjectIdAsync(projectId);
        return ApiResponse<List<TaskResponse>>.Ok(tasks.Select(Map).ToList());
    }

    public async Task<ApiResponse<TaskResponse>> CreateAsync(Guid projectId, CreateTaskRequest request, Guid userId)
    {
        var project = await projectRepository.GetByIdAsync(projectId, userId);
        if (project == null) return ApiResponse<TaskResponse>.Fail("Project not found.");

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            ProjectId = projectId
        };

        await taskRepository.AddAsync(task);
        await taskRepository.SaveChangesAsync();

        return ApiResponse<TaskResponse>.Ok(Map(task), "Task created.");
    }

    public async Task<ApiResponse<TaskResponse>> UpdateStatusAsync(Guid taskId, UpdateTaskStatusRequest request, Guid userId)
    {
        var task = await taskRepository.GetByIdAsync(taskId);
        if (task == null) return ApiResponse<TaskResponse>.Fail("Task not found.");

        // Verify ownership through project
        var project = await projectRepository.GetByIdAsync(task.ProjectId, userId);
        if (project == null) return ApiResponse<TaskResponse>.Fail("Access denied.");

        task.Status = request.Status;

        await taskRepository.UpdateAsync(task);
        await taskRepository.SaveChangesAsync();

        return ApiResponse<TaskResponse>.Ok(Map(task), "Task status updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid taskId, Guid userId)
    {
        var task = await taskRepository.GetByIdAsync(taskId);
        if (task == null) return ApiResponse<bool>.Fail("Task not found.");

        var project = await projectRepository.GetByIdAsync(task.ProjectId, userId);
        if (project == null) return ApiResponse<bool>.Fail("Access denied.");

        await taskRepository.DeleteAsync(task);
        await taskRepository.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Task deleted.");
    }

    private static TaskResponse Map(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status.ToString(),
        Priority = t.Priority.ToString(),
        DueDate = t.DueDate,
        ProjectName = t.Project.Name,  
        CreatedAt = t.CreatedAt
    };
}
