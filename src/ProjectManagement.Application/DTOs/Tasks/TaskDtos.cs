using System.ComponentModel.DataAnnotations;
using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Application.DTOs.Tasks;

public class CreateTaskRequest
{
    [Required] public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
}

public class UpdateTaskStatusRequest
{
    [Required] public ProjectTaskStatus Status { get; set; }
}

public class TaskResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public string ProjectName { get; set; } = string.Empty;  
    public DateTime CreatedAt { get; set; }
}
