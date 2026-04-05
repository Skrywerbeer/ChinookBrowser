using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class TrackEntityTypeConfiguration : IEntityTypeConfiguration<Track>
{
	public void Configure(EntityTypeBuilder<Track> builder)
	{
		builder
			.HasKey(t => t.TrackId);
		builder
			.Property(t => t.Name)
			.HasColumnType("NVARCHAR(200)");
		builder
			.HasOne(t => t.Album);
		builder
			.Navigation(t => t.Album);
		builder
			.HasOne(t => t.MediaType);
		builder
			.Navigation(t => t.MediaType);
		builder
			.HasOne(t => t.Genre);
		builder
			.Navigation(t => t.Genre);
		builder
			.Property(t => t.Composer)
			.HasColumnType("NVARCHAR(200)");
		builder
			.Property(t => t.UnitPrice)
			.HasColumnType("NUMERIC(10, 2)");
	}
}