using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Infrastructure;

public class Artist
{
	public int ArtistId { get; set; }
	public required string Name { get; set; }
	[JsonIgnore]
	public List<Album> Albums { get; set; } = new();
}