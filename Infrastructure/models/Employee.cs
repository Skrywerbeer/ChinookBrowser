using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Infrastructure;

public class Employee
{
	public int EmployeeId { get; set; }
	[ForeignKey(nameof(Employee))]
	[Column("ReportsTo")]
	public int? ReportsToId { get; set; }
	[JsonIgnore] public Employee? ReportsTo { get; set; }
	public required string FirstName { get; set; }
	public required string LastName { get; set; }
	public string? Title { get; set; }
	public DateTime BirthDate { get; set; }
	public DateTime HireDate { get; set; }
	public required string Address { get; set; }
	public string? City { get; set; }
	public string? State { get; set; }
	public required string Country { get; set; }
	public string? PostalCode { get; set; }
	[Phone] public string? Phone { get; set; }
	[Phone] public string? Fax { get; set; }
	public required string Email { get; set; }
	
}