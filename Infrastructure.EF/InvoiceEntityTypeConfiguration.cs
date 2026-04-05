using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class InvoiceEntityTypeConfiguration : IEntityTypeConfiguration<Invoice>
{
	public void Configure(EntityTypeBuilder<Invoice> builder)
	{
		builder
			.HasKey(i => i.InvoiceId);
		builder
			.HasOne(i => i.Customer);
		builder
			.Navigation(i => i.Customer);
		builder
			.Property(i => i.BillingAddress)
			.HasColumnType("NVARCHAR(70)");
		builder
			.Property(i => i.BillingCity)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(i => i.BillingState)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(i => i.BillingCountry)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(i => i.BillingPostalCode)
			.HasColumnType("NVARCHAR(10)");
		builder
			.Property(i => i.Total)
			.HasColumnType("NUMERIC(10, 2)");
	}
}