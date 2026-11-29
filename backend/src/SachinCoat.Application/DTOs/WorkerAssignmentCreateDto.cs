using System;
using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class WorkerAssignmentCreateDto
{
    [Required]
    public int ProjectId { get; set; }

    [Required]
    public int WorkerId { get; set; }

    public DateTime? AssignedDate { get; set; }

    public bool IsPrimaryWorker { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;
}