using System.Text.Json.Serialization;
namespace ClubEventApi.Models;

public class Club
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [JsonIgnore]
    public List<Event> Events { get; set; } = new();
}