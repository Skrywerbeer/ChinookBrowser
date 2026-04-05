using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class PlaylistTrackEntityTypeConfiguration : IEntityTypeConfiguration<PlaylistTrack>
{
	public void Configure(EntityTypeBuilder<PlaylistTrack> builder)
	{
		builder
			.HasKey(p => new { p.PlaylistId, p.TrackId });
		builder
			.HasOne(p => p.Playlist);
		builder
			.Navigation(p => p.Playlist);
		builder
			.HasOne(p => p.Track);
		builder
			.Navigation(p => p.Track);
	}
}