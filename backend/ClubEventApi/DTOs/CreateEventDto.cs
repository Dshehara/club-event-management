using System.ComponentModel.DataAnnotations;

namespace ClubEventApi.DTOs;

public class CreateEventDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime EventDate { get; set; }

    [Required]
    [StringLength(150)]
    public string Venue { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int Capacity { get; set; }
}