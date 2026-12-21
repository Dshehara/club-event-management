using ClubEventApi.DTOs;
using ClubEventApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClubEventApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClubsController : ControllerBase
{
    private static readonly List<Club> _clubs = new()
    {
        new Club { Id = 1, Name = "Code Club", Description = "Learn programming together"},
        new Club { Id = 2, Name = "Debate Society", Description = "Weekly debate sessions"}
    };

    private static int _nextId = 3;

    [HttpGet]
    public ActionResult<IEnumerable<Club>> GetAll()
    {
        return Ok(_clubs);
    }

    [HttpGet("{id}")]
    public ActionResult<Club> GetById(int id)
    {
        var club = _clubs.FirstOrDefault(c => c.Id == id);

        if (club == null)
        {
            return NotFound();
        }

        return Ok(club);
    }

    [HttpPost]
    public ActionResult<Club> Create(CreateClubDto dto)
    {
        var club = new Club
        {
            Id = _nextId++,
            Name = dto.Name,
            Description = dto.Description
        };

        _clubs.Add(club);

        return CreatedAtAction(nameof(GetById), new { id = club.Id }, club);
    }

    [HttpPut("{id}")]
public IActionResult Update(int id, UpdateClubDto dto)
{
    var club = _clubs.FirstOrDefault(c => c.Id == id);

    if (club == null)
    {
        return NotFound();
    }

    club.Name = dto.Name;
    club.Description = dto.Description;

    return NoContent();
}

[HttpDelete("{id}")]
public IActionResult Delete(int id)
{
    var club = _clubs.FirstOrDefault(c => c.Id == id);

    if (club == null)
    {
        return NotFound();
    }

    _clubs.Remove(club);

    return NoContent();
}
}