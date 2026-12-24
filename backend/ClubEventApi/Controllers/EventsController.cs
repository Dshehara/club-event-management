using ClubEventApi.Data;
using ClubEventApi.DTOs;
using ClubEventApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
}