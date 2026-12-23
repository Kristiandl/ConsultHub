using System.ComponentModel.DataAnnotations;
namespace ConsultHub.Api.Dtos;

public record ProjectDto(int Id, string Name, int CustomerId, string CustomerName);
public record CreateProjectDto(
    [Required, StringLength(200, MinimumLength = 1)] string Name,
    int CustomerId);