using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

using Infrastructure;

public class Invoice
{
	public int InvoiceId { get; set; }
	[ForeignKey(nameof(Customer))]
	public int CustomerId { get; set; }
	[JsonIgnore]
	public Customer Customer { get; set; }
	public DateTime InvoiceDate { get; set; }
	public string BillingAddress { get; set; }
	public string? BillingCity { get; set; }
	public string? BillingState { get; set; }
	public string BillingCountry { get; set; }
	public string? BillingPostalCode { get; set; }
	public decimal Total { get; set; }
}