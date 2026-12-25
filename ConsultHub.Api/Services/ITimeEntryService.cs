using ConsultHub.Api.Dtos;

namespace ConsultHub.Api.Services;

public interface ITimeEntryService
{
    Task<List<TimeEntryDto>> GetAllAsync(int? userId, DateOnly? from, DateOnly? to);
    Task<TimeEntryDto?> GetByIdAsync(int id);
    Task<ServiceResult<TimeEntryDto>> CreateAsync(CreateTimeEntryDto dto);
    Task<ServiceResult<TimeEntryDto>> UpdateAsync(int id, UpdateTimeEntryDto dto);
    Task<bool> DeleteAsync(int id);
}