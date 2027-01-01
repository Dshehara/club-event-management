
using ClubEventApi.Data;
using ClubEventApi.DTOs;
using ClubEventApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Microsoft.AspNetCore.Authorization;

namespace ClubEventApi.Controllers;

[ApiController]
[Route("api")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EventsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("clubs/{clubId}/events")]
    public async Task<ActionResult<IEnumerable<Event>>> GetByClub(int clubId)
    {
        var clubExists = await _context.Clubs.AnyAsync(c => c.Id == clubId);

        if (!clubExists)
        {
            return NotFound();
        }

        var events = await _context.Events
            .Where(e => e.ClubId == clubId)
            .OrderBy(e => e.EventDate)
            .ToListAsync();

        return Ok(events);
    }

    [HttpGet("events/{id}")]
    public async Task<ActionResult<Event>> GetById(int id)
    {
        var ev = await _context.Events.FindAsync(id);

        if (ev == null)
        {
            return NotFound();
        }

        return Ok(ev);
    }

    [Authorize(Roles = "Admin,Officer")]
    [HttpPost("clubs/{clubId}/events")]
    public async Task<ActionResult<Event>> Create(int clubId, CreateEventDto dto)
    {
        var clubExists = await _context.Clubs.AnyAsync(c => c.Id == clubId);

        if (!clubExists)
        {
            return NotFound();
        }

        if (dto.EventDate <= DateTime.Now)
        {
            return BadRequest("The event date must be in the future.");
        }

        var ev = new Event
        {
            ClubId = clubId,
            Title = dto.Title,
            Description = dto.Description,
            EventDate = dto.EventDate,
            Venue = dto.Venue,
            Capacity = dto.Capacity
        };

        _context.Events.Add(ev);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ev.Id }, ev);
    }

    [Authorize(Roles = "Admin,Officer")]
    [HttpPut("events/{id}")]
    public async Task<IActionResult> Update(int id, UpdateEventDto dto)
    {
        var ev = await _context.Events.FindAsync(id);

        if (ev == null)
        {
            return NotFound();
        }

        if (dto.EventDate <= DateTime.Now)
        {
            return BadRequest("The event date must be in the future.");
        }

        if (dto.Capacity < ev.RegisteredCount)
        {
            return Conflict("Capacity cannot be lower than the number of registrations.");
        }

        ev.Title = dto.Title;
        ev.Description = dto.Description;
        ev.EventDate = dto.EventDate;
        ev.Venue = dto.Venue;
        ev.Capacity = dto.Capacity;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "Admin,Officer")]
    [HttpDelete("events/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ev = await _context.Events.FindAsync(id);

        if (ev == null)
        {
            return NotFound();
        }

        _context.Events.Remove(ev);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1451 or 1217 })
        {
            return Conflict("This event has registrations, so it cannot be deleted.");
        }

        return NoContent();
    }
}