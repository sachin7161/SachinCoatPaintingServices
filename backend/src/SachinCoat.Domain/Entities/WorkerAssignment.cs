using System;
using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Domain.Entities;

public class WorkerAssignment
{
    public int WorkerAssignmentId { get; set; }

    [Required]
    public int ProjectId { get; set; }

    [Required]
    public int WorkerId { get; set; }

    public DateTime AssignedDate { get; set; }

    public bool IsPrimaryWorker { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }
}