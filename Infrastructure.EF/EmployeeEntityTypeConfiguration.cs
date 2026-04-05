using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF;

public class EmployeeEntityTypeConfiguration : IEntityTypeConfiguration<Employee>
{
	public void Configure(EntityTypeBuilder<Employee> builder)
	{
		builder
			.HasKey(e => e.EmployeeId);
		builder
			.HasOne(e => e.ReportsTo);
		builder
			.Navigation(e => e.ReportsTo);
		builder
			.Property(e => e.ReportsToId)
			.HasColumnName("ReportsTo");
		builder
			.Property(e => e.FirstName)
			.HasColumnType("NVARCHAR(20)");
		builder
			.Property(e => e.LastName)
			.HasColumnType("NVARCHAR(20)");
		builder
			.Property(e => e.Title)
			.HasColumnType("NVARCHAR(30)");
		builder
			.Property(e => e.Address)
			.HasColumnType("NVARCHAR(70)");
		builder
			.Property(e => e.City)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(e => e.State)
			.HasColumnType("NVARCHAR(40)");
		builder
			.Property(e => e.PostalCode)
			.HasColumnType("NVARCHAR(10)");
		builder
			.Property(e => e.Phone)
			.HasColumnType("NVARCHAR(10)");
		builder
			.Property(e => e.Fax)
			.HasColumnType("NVARCHAR(10)");
		builder
			.Property(e => e.Email)
			.HasColumnType("NVARCHAR(60)");
	}
}