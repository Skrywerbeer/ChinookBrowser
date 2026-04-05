using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class InvoiceItemEntityTypeConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
	public void Configure(EntityTypeBuilder<InvoiceItem> builder)
	{
		builder
			.HasKey(i => i.InvoiceLineId);
		builder
			.HasOne(i => i.Invoice);
		builder
			.Navigation(i => i.Invoice);
		builder
			.HasOne(i => i.Track);
		builder
			.Navigation(i => i.Track);
		builder
			.Property(i => i.UnitPrice)
			.HasColumnType("NUMERIC(10, 2)");
	}
}