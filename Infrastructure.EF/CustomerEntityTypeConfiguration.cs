using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class CustomerEntityTypeConfiguration : IEntityTypeConfiguration<Customer>
{
	public void Configure(EntityTypeBuilder<Customer> builder)
	{
		builder
			.HasKey(c => c.CustomerId);
		builder
			.Property(c => c.FirstName)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(c => c.LastName)
			.HasColumnType("NVARCHAR(20)");
		builder
			.Property(c => c.Company)
			.HasColumnType("NVARCHAR(80)");
		builder
			.Property(c => c.Address)
			.HasColumnType("NVARCHAR(70)");
		builder
			.Property(c => c.City)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(c => c.State)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(c => c.Country)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(c => c.PostalCode)
			.HasColumnType("NVARCHAR(10)");
		builder
			.Property(c => c.Phone)
			.HasColumnType("NVARCHAR(24)");
		builder
			.Property(c => c.Fax)
			.HasColumnType("NVARCHAR(24)");
		builder
			.Property(c => c.Email)
			.HasColumnType("NVARCHAR(60)");
		builder
			.HasOne(c => c.SupportRep);
		builder
			.Navigation(c => c.SupportRep);

	}
}