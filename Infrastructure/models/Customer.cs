using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Infrastructure;

public class Customer
{
	public int CustomerId { get; set; }
	public required string FirstName { get; set; }
	public required string LastName { get; set; }
	public string? Company { get; set; }
	public required string Address { get; set; }
	public string? City { get; set; }
	public string? State { get; set; }
	public required string Country { get; set; }
	public string? PostalCode { get; set; }
	[Phone]
	public string? Phone { get; set; }
	[Phone]
	public string? Fax { get; set; }
	[EmailAddress]
	public required string Email { get; set; }
	[ForeignKey(nameof(Employee))]
	public int SupportRepId { get; set; }
	[JsonIgnore]
	public Employee SupportRep { get; set; }
}