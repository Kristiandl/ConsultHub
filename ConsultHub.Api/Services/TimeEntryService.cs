using System.Linq.Expressions;
using ConsultHub.Api.Data;
using ConsultHub.Api.Dtos;
using ConsultHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsultHub.Api.Services;

public class TimeEntryService : ITimeEntryService
{
    private const decimal MaxHoursPerDay = 24m;

    // Én fælles projektion, så Select ikke gentages flere steder.
    // Skal være et Expression, så EF kan oversætte den til SQL.
    private static readonly Expression<Func<TimeEntry, TimeEntryDto>> ToDto =
        t => new TimeEntryDto(
            t.Id,
            t.UserId,
            t.User.Name,
            t.ProjectId,
            t.Project.Name,
            t.Date,
            t.Hours,
            t.Note,
            t.CreatedAt);

    private readonly AppDbContext _db;

    public TimeEntryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TimeEntryDto>> GetAllAsync(int? userId, DateOnly? from, DateOnly? to)
    {
        var query = _db.TimeEntries.AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(t => t.UserId == userId.Value);
        }

        if (from.HasValue)
        {
            query = query.Where(t => t.Date >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(t => t.Date <= to.Value);
        }

        return await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Select(ToDto)
            .ToListAsync();
    }

    public async Task<TimeEntryDto?> GetByIdAsync(int id)
    {
        return await _db.TimeEntries
            .Where(t => t.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult<TimeEntryDto>> CreateAsync(CreateTimeEntryDto dto)
    {
        var userExists = await _db.Users.AnyAsync(u => u.Id == dto.UserId);
        if (!userExists)
        {
            return ServiceResult<TimeEntryDto>.Fail(
                ServiceError.Invalid, $"Brugeren med id {dto.UserId} findes ikke.");
        }

        var projectExists = await _db.Projects.AnyAsync(p => p.Id == dto.ProjectId);
        if (!projectExists)
        {
            return ServiceResult<TimeEntryDto>.Fail(
                ServiceError.Invalid, $"Projektet med id {dto.ProjectId} findes ikke.");
        }

        var limitError = await CheckDailyLimitAsync(dto.UserId, dto.Date, dto.Hours, excludeEntryId: null);
        if (limitError is not null)
        {
            return ServiceResult<TimeEntryDto>.Fail(ServiceError.Invalid, limitError);
        }

        var entry = new TimeEntry
        {
            UserId = dto.UserId,
            ProjectId = dto.ProjectId,
            Date = dto.Date,
            Hours = dto.Hours,
            Note = dto.Note
        };

        _db.TimeEntries.Add(entry);
        await _db.SaveChangesAsync();

        var created = await GetByIdAsync(entry.Id);
        return ServiceResult<TimeEntryDto>.Ok(created!);
    }

    public async Task<ServiceResult<TimeEntryDto>> UpdateAsync(int id, UpdateTimeEntryDto dto)
    {
        var entry = await _db.TimeEntries.FindAsync(id);
        if (entry is null)
        {
            return ServiceResult<TimeEntryDto>.Fail(
                ServiceError.NotFound, $"Timeregistreringen med id {id} findes ikke.");
        }

        var projectExists = await _db.Projects.AnyAsync(p => p.Id == dto.ProjectId);
        if (!projectExists)
        {
            return ServiceResult<TimeEntryDto>.Fail(
                ServiceError.Invalid, $"Projektet med id {dto.ProjectId} findes ikke.");
        }

        // Den registrering, vi retter, skal ikke tælle med i dagens sum
        var limitError = await CheckDailyLimitAsync(entry.UserId, dto.Date, dto.Hours, excludeEntryId: id);
        if (limitError is not null)
        {
            return ServiceResult<TimeEntryDto>.Fail(ServiceError.Invalid, limitError);
        }

        entry.ProjectId = dto.ProjectId;
        entry.Date = dto.Date;
        entry.Hours = dto.Hours;
        entry.Note = dto.Note;

        await _db.SaveChangesAsync();

        var updated = await GetByIdAsync(id);
        return ServiceResult<TimeEntryDto>.Ok(updated!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entry = await _db.TimeEntries.FindAsync(id);
        if (entry is null)
        {
            return false;
        }

        _db.TimeEntries.Remove(entry);
        await _db.SaveChangesAsync();
        return true;
    }

    // Returnerer en fejlbesked, hvis grænsen på 24 timer overskrides, ellers null
    private async Task<string?> CheckDailyLimitAsync(
        int userId, DateOnly date, decimal newHours, int? excludeEntryId)
    {
        var query = _db.TimeEntries.Where(t => t.UserId == userId && t.Date == date);

        if (excludeEntryId.HasValue)
        {
            query = query.Where(t => t.Id != excludeEntryId.Value);
        }

        var alreadyLogged = await query.SumAsync(t => t.Hours);

        if (alreadyLogged + newHours > MaxHoursPerDay)
        {
            var remaining = MaxHoursPerDay - alreadyLogged;
            return $"Maks. {MaxHoursPerDay} timer pr. dag. Der er allerede registreret {alreadyLogged} timer den {date:yyyy-MM-dd}, så der er {remaining} timer tilbage.";
        }

        return null;
    }
}