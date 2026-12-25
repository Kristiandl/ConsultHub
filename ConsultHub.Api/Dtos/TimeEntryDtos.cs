using System.ComponentModel.DataAnnotations;

namespace ConsultHub.Api.Dtos;

public record TimeEntryDto(
    int Id,
    int UserId,
    string UserName,
    int ProjectId,
    string ProjectName,
    DateOnly Date,
    decimal Hours,
    string? Note,
    DateTime CreatedAt);

public record CreateTimeEntryDto(
    int UserId,
    int ProjectId,
    DateOnly Date,
    [Range(0.01, 24)] decimal Hours,
    [StringLength(500)] string? Note);

public record UpdateTimeEntryDto(
    int ProjectId,
    DateOnly Date,
    [Range(0.01, 24)] decimal Hours,
    [StringLength(500)] string? Note);