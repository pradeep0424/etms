using System.ComponentModel.DataAnnotations;

namespace ETMS.Application.Dtos;

/// <summary>
/// Request payload to update a task's status.
/// </summary>
public sealed record UpdateTaskStatusDto(
    [Range(1, int.MaxValue)]
    int StatusId
);


