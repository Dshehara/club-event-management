using System.Text.Json.Serialization;

namespace ClubEventApi.Models;

public class EventRegistration
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EventId { get; set; }
    public DateTime RegisteredAt { get; set; }

    [JsonIgnore]
    public AppUser? User { get; set; }

    [JsonIgnore]
    public Event? Event { get; set; }
}