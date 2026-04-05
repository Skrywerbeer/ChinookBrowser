using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Infrastructure;

public class Track
{
	public int TrackId { get; set; }
	public required string Name { get; set; }
	public int AlbumId { get; set; }
	[JsonIgnore]
	public Album? Album { get; set; } 
	public int MediaTypeId { get; set; }
	[JsonIgnore]
	public MediaType MediaType { get; set; } = null!;
	public int GenreId { get; set; }
	[JsonIgnore]
	public Genre? Genre { get; set; }
	public string? Composer { get; set; }
	public int Milliseconds { get; set; }
	public int Bytes { get; set; }
	public decimal UnitPrice { get; set; }
}