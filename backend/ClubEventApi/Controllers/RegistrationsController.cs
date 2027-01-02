using ClubEventApi.Data;
using ClubEventApi.DTOs;
using ClubEventApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace ClubEventApi.Controllers;

[ApiController]
[Authorize]
[Route("api/events/{eventId}/registrations")]
public class RegistrationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RegistrationsController(AppDbContext context)
    {
        _context = context;
    }

    private int CurrentUserId => int.Parse(User.FindFirst("sub")!.Value);

    private bool IsStaff => User.IsInRole("Admin") || User.IsInRole("Officer");

    [HttpPost]
    public async Task<ActionResult<RegistrationResponseDto>> Register(int eventId)
    {
        var ev = await _context.Events.FindAsync(eventId);

        if (ev == null)
        {
            return NotFound("Event not found.");
        }

        var user = await _context.Users.FindAsync(CurrentUserId);

        if (user == null)
        {
            return Unauthorized();
        }

        if (ev.EventDate <= DateTime.Now)
        {
            return Conflict("This event has already started, so registration is closed.");
        }

        var alreadyRegistered = await _context.EventRegistrations
            .AnyAsync(r => r.EventId == eventId && r.UserId == user.Id);

        if (alreadyRegistered)
        {
            return Conflict("You are already registered for this event.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var seatReserved = await _context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE `Events` SET RegisteredCount = RegisteredCount + 1 WHERE Id = {eventId} AND RegisteredCount < Capacity");

        if (seatReserved == 0)
        {
            return Conflict("This event is full.");
        }

        var registration = new EventRegistration
        {
            UserId = user.Id,
            EventId = eventId,
            RegisteredAt = DateTime.UtcNow
        };

        try
        {
            _context.EventRegistrations.Add(registration);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry })
        {
            return Conflict("You are already registered for this event.");
        }

        var response = new RegistrationResponseDto
        {
            Id = registration.Id,
            EventId = eventId,
            UserId = user.Id,
            UserFullName = user.FullName,
            UserEmail = user.Email,
            RegisteredAt = registration.RegisteredAt
        };

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [Authorize(Roles = "Admin,Officer")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RegistrationResponseDto>>> GetAll(int eventId)
    {
        var eventExists = await _context.Events.AnyAsync(e => e.Id == eventId);

        if (!eventExists)
        {
            return NotFound();
        }

        var registrations = await _context.EventRegistrations
            .Where(r => r.EventId == eventId)
            .OrderBy(r => r.RegisteredAt)
            .Select(r => new RegistrationResponseDto
            {
                Id = r.Id,
                EventId = r.EventId,
                UserId = r.UserId,
                UserFullName = r.User!.FullName,
                UserEmail = r.User!.Email,
                RegisteredAt = r.RegisteredAt
            })
            .ToListAsync();

        return Ok(registrations);
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> Cancel(int eventId, int userId)
    {
        if (userId != CurrentUserId && !IsStaff)
        {
            return Forbid();
        }

        var registration = await _context.EventRegistrations
            .FirstOrDefaultAsync(r => r.EventId == eventId && r.UserId == userId);

        if (registration == null)
        {
            return NotFound();
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.EventRegistrations.Remove(registration);
        await _context.SaveChangesAsync();

        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE `Events` SET RegisteredCount = RegisteredCount - 1 WHERE Id = {eventId} AND RegisteredCount > 0");

        await transaction.CommitAsync();

        return NoContent();
    }
}