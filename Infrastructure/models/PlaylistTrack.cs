using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure;

[Table("playlist_track")]

public class PlaylistTrack
{
	public int PlaylistId { get; set; }
	public Playlist Playlist { get; set;}
	public int TrackId { get; set; }
	public Track Track { get; set; }
}