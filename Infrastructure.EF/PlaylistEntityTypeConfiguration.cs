using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class PlaylistEntityTypeConfiguration : IEntityTypeConfiguration<Playlist>
{
	public void Configure(EntityTypeBuilder<Playlist> builder)
	{
		builder
			.HasKey(p => p.PlaylistId);
		builder
			.Property(p => p.Name)
			.HasColumnType("NVARCHAR(120)");
	}
}