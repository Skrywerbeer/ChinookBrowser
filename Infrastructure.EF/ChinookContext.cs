using Microsoft.EntityFrameworkCore;
using Infrastructure;
using Infrastructure.Db;

namespace Infrastructure.EF;

public class ChinookContext(string filename) : DbContext
{
	public DbSet<Album> Albums { get; set; }
	public DbSet<Artist> Artists { get; set; }
	public DbSet<Customer> Customers { get; set; }
	public DbSet<Employee> Employees { get; set; }
	public DbSet<Genre> Genres { get; set; }
	public DbSet<Invoice> Invoices { get; set; }
	public DbSet<InvoiceItem> InvoiceItems { get; set; }
	public DbSet<MediaType> MediaTypes { get; set; }
	public DbSet<Playlist> Playlists { get; set; }
	public DbSet<PlaylistTrack> PlaylistTracks { get; set; }
	public DbSet<Track> Tracks { get; set; }
		
	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		string path = Path.Combine(Environment.CurrentDirectory, filename);
		string connectionString = $"Data Source={path}";
		Console.WriteLine($"Connecting to: {path}");
		optionsBuilder.UseSqlite(connectionString);
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		new AlbumEntityTypeConfiguration().Configure(modelBuilder.Entity<Album>());
		new ArtistEntityTypeConfiguration().Configure(modelBuilder.Entity<Artist>());
		new CustomerEntityTypeConfiguration().Configure(modelBuilder.Entity<Customer>());
		new EmployeeEntityTypeConfiguration().Configure(modelBuilder.Entity<Employee>());
		new GenreEntityTypeConfiguration().Configure(modelBuilder.Entity<Genre>());
		new InvoiceEntityTypeConfiguration().Configure(modelBuilder.Entity<Invoice>());
		new InvoiceItemEntityTypeConfiguration().Configure(modelBuilder.Entity<InvoiceItem>());
		new MediaTypeEntityTypeConfiguration().Configure(modelBuilder.Entity<MediaType>());
		new PlaylistEntityTypeConfiguration().Configure(modelBuilder.Entity<Playlist>());
		new PlaylistTrackEntityTypeConfiguration().Configure(modelBuilder.Entity<PlaylistTrack>());
		new TrackEntityTypeConfiguration().Configure(modelBuilder.Entity<Track>());
	}
}