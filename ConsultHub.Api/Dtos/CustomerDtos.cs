namespace ConsultHub.Api.Dtos;
using System.ComponentModel.DataAnnotations;

public record CustomerDto(int Id, string Name);

public record CreateCustomerDto([Required, StringLength(200, MinimumLength = 1)] string Name);