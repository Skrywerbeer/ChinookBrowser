using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Infrastructure;

public class Album
{
	public int AlbumId { get; set; }
	public string Title { get; set; }
	public int ArtistId { get; set; }
	[JsonIgnore]
	public Artist Artist { get; set; }
}