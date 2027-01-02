using MySqlConnector;
using ClubEventApi.Data;
using ClubEventApi.DTOs;
using ClubEventApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ClubEventApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClubsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClubsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Club>>> GetAll()
    {
        var clubs = await _context.Clubs.ToListAsync();
        return Ok(clubs);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Club>> GetById(int id)
    {
        var club = await _context.Clubs.FindAsync(id);

        if (club == null)
        {
            return NotFound();
        }

        return Ok(club);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Club>> Create(CreateClubDto dto)
    {
        var club = new Club
        {
            Name = dto.Name,
            Description = dto.Description
        };

        try
        {

            _context.Clubs.Add(club);
            await _context.SaveChangesAsync();
        }
         catch (DbUpdateException ex) when (ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry })
        {
            return Conflict($"A club named '{dto.Name}' already exists.");
        }

        return CreatedAtAction(nameof(GetById), new { id = club.Id }, club);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateClubDto dto)
    {
        var club = await _context.Clubs.FindAsync(id);

        if (club == null)
        {
            return NotFound();
        }

        club.Name = dto.Name;
        club.Description = dto.Description;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry })
        {
            return Conflict($"A club named '{dto.Name}' already exists.");
        }

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var club = await _context.Clubs.FindAsync(id);

        if (club == null)
        {
            return NotFound();
        }

        _context.Clubs.Remove(club);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1451 or 1217 })
        {
            return Conflict("This club still has events, so it cannot be deleted.");
        }

        return NoContent();
    }
}