using System.Net.Http.Json;
using System.Text.Json;

namespace Infrastructure;

public class HttpChinookDatabase : IChinookDatabase
{
	private HttpClient _client;
	
	public Dictionary<int, Album> Albums { get; set; } = new();
	public Dictionary<int, Artist> Artists { get; set; } = new();
	public Dictionary<int, Customer> Customers { get; set; } = new();
	public Dictionary<int, Employee> Employees { get; set; } = new();
	public Dictionary<int, Genre> Genres { get; set; } = new();
	public Dictionary<int, Invoice> Invoices { get; set; } = new();
	public Dictionary<int, InvoiceItem> InvoiceItems { get; set; } = new();
	public Dictionary<int, MediaType> MediaTypes { get; set; } = new();
	public Dictionary<int, Playlist> Playlists { get; set; } = new();
	public Dictionary<(int, int), PlaylistTrack> PlaylistTracks { get; set; } = new();
	public Dictionary<int, Track> Tracks { get; set; } = new();

	public async Task Populate()
	{
		// await Task.WhenAll([
		// 	PopulateEntityAsync("data/albums.json", Albums, album => album.AlbumId),
		// 	PopulateEntityAsync("data/artists.json", Artists, artist => artist.ArtistId)
		// ]);
		await PopulateEntityAsync("data/albums.json", Albums, album => album.AlbumId);
		await PopulateEntityAsync("data/artists.json", Artists, artist => artist.ArtistId);
		await PopulateEntityAsync("data/customers.json", Customers, customer => customer.CustomerId);
		await PopulateEntityAsync("data/employees.json", Employees, employee => employee.EmployeeId);
		await PopulateEntityAsync("data/genres.json", Genres, genre => genre.GenreId);
		await PopulateEntityAsync("data/invoices.json", Invoices, invoice => invoice.InvoiceId);
		await PopulateEntityAsync("data/invoiceItems.json", InvoiceItems, invoiceItem => invoiceItem.InvoiceLineId);
		await PopulateEntityAsync("data/mediaTypes.json", MediaTypes, mediaType => mediaType.MediaTypeId);
		await PopulateEntityAsync("data/playlists.json", Playlists, playlist => playlist.PlaylistId);
		await PopulateEntityAsync("data/playlistTracks.json", PlaylistTracks, playlistTrack => (playlistTrack.PlaylistId, playlistTrack.TrackId));
		await PopulateEntityAsync("data/tracks.json", Tracks, track => track.TrackId);
	}

	public void ConnectRelations()
	{
		
		foreach (Album album in Albums.Values.ToList())
		{
			album.Artist = Artists[album.ArtistId];
			album.Artist.Albums.Add(album);
		}

		foreach (Customer customer in Customers.Values.ToList())
		{
			customer.SupportRep = Employees[customer.SupportRepId];
		}
		
		foreach (Employee employee in Employees.Values.ToList()) 
		{
			if (employee.ReportsToId is not null)
				employee.ReportsTo = Employees[(int)employee.ReportsToId];
		}
		
		foreach (Invoice invoice in Invoices.Values.ToList())
		{
			invoice.Customer = Customers[invoice.CustomerId];
		}
		
		foreach (InvoiceItem invoiceItem in InvoiceItems.Values.ToList())
		{
			invoiceItem.Invoice = Invoices[invoiceItem.InvoiceId];
			invoiceItem.Track = Tracks[invoiceItem.TrackId];
		}
		
		foreach (PlaylistTrack playlistTrack in PlaylistTracks.Values.ToList())
		{
			playlistTrack.Playlist = Playlists[playlistTrack.PlaylistId];
			playlistTrack.Track = Tracks[playlistTrack.TrackId];
		}
		
		foreach (Track track in Tracks.Values.ToList())
		{
			track.Album = Albums[track.AlbumId];
			track.Genre = Genres[track.GenreId];
			track.MediaType = MediaTypes[track.MediaTypeId];
		}
	}
	
	public HttpChinookDatabase(HttpClient client)
	{
		_client = client;
		// Populate();
		// ConnectRelations();
	}

	private async Task PopulateEntityAsync<T, TKey>(
		string filename,
		Dictionary<TKey, T> dictionary,
		Func<T, TKey> keyProperty)  where T : class where TKey : notnull 
	{
		List<T>? list = await _client.GetFromJsonAsync<List<T>>(filename);
		if (list is null)
			throw new IOException();
		foreach (T item in list)
		{
			dictionary.Add(keyProperty(item), item);
		}
	}
}
