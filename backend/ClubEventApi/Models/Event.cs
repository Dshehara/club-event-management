using System.Text.Json.Serialization;

namespace ClubEventApi.Models;

public class Event
{
    public int Id { get; set; }
    public int ClubId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Venue { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int RegisteredCount { get; set; }

    [JsonIgnore]
    public Club? Club { get; set; }
}