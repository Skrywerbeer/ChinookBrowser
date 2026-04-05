using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class ArtistEntityTypeConfiguration : IEntityTypeConfiguration<Artist>
{
	public void Configure(EntityTypeBuilder<Artist> builder)
	{
		builder
			.HasKey(a => a.ArtistId);
		builder
			.Property(a => a.Name)
			.HasMaxLength(160);
		builder
			.HasMany(artist => artist.Albums)
			.WithOne(album => album.Artist)
			.HasForeignKey(artist => artist.AlbumId);
		builder
			.Navigation(a => a.Albums);
	}
}