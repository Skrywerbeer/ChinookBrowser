using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure;

public class Playlist
{
	public int PlaylistId { get; set; }
	public string Name { get; set; }
}