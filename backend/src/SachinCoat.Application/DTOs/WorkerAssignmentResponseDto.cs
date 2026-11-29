using System;

namespace SachinCoat.Application.DTOs;

public class WorkerAssignmentResponseDto
{
    public int WorkerAssignmentId { get; set; }

    public int ProjectId { get; set; }
    public string? ProjectName { get; set; }

    public int WorkerId { get; set; }
    public string? WorkerName { get; set; }
    public string? WorkerPhone { get; set; }

    public DateTime AssignedDate { get; set; }

    public bool IsPrimaryWorker { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }
}