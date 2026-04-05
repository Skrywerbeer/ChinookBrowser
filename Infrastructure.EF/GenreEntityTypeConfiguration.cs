using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class GenreEntityTypeConfiguration : IEntityTypeConfiguration<Genre>
{
	public void Configure(EntityTypeBuilder<Genre> builder)
	{
		builder
			.HasKey(g => g.GenreId);
		builder
			.Property(g => g.Name)
			.HasColumnType("NVARCHAR(120)")
			.IsRequired();
	}
}