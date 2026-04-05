using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Db;

public class AlbumEntityTypeConfiguration : IEntityTypeConfiguration<Album>
{
	public void Configure(EntityTypeBuilder<Album> builder)
	{
		builder
			.Property(a => a.Title)
			.HasMaxLength(160);
		builder
			.Navigation(a => a.Artist);
		builder
			.HasKey(a => a.AlbumId);
	}
}
