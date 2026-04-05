namespace Infrastructure;

public interface IChinookDatabase
{
	public Dictionary<int, Album> Albums { get; set; }
	public Dictionary<int, Artist> Artists { get; set; }
	public Dictionary<int, Customer> Customers { get; set; }
	public Dictionary<int, Employee> Employees { get; set; }
	public Dictionary<int, Genre> Genres { get; set; }
	public Dictionary<int, Invoice> Invoices { get; set; }
	public Dictionary<int, InvoiceItem> InvoiceItems { get; set; }
	public Dictionary<int, MediaType> MediaTypes { get; set; }
	public Dictionary<int, Playlist> Playlists { get; set; }

	public Task Populate();
}