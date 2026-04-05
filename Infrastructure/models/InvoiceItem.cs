using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Infrastructure;

[Table("invoice_items")]
public class InvoiceItem
{
	
	public int InvoiceLineId { get; set; }
	[ForeignKey(nameof(Invoice))]
	public int InvoiceId { get; set; }
	[JsonIgnore]
	public Invoice Invoice { get; set; }
	[ForeignKey(nameof(Track))]
	public int TrackId { get; set; }
	[JsonIgnore]
	public Track Track { get; set; }
	public decimal UnitPrice { get; set; }
	public int Quantity { get; set; }
}