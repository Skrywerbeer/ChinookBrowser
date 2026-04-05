using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class MediaTypeEntityTypeConfiguration : IEntityTypeConfiguration<MediaType>
{
	public void Configure(EntityTypeBuilder<MediaType> builder)
	{
		builder
			.HasKey(m => m.MediaTypeId);
		builder
			.Property(m => m.Name)
			.HasColumnType("NVARCHAR(200)");
	}
}