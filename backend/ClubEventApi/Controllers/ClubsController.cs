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
}