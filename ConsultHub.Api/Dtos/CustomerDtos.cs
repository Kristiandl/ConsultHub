namespace ConsultHub.Api.Dtos;

public record CustomerDto(int Id, string Name);
public record CreateCustomerDto(string Name);