using System.ComponentModel.DataAnnotations;

namespace ClubEventApi.DTOs;

public class RegisterForEventDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }
}