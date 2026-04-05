using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

using Infrastructure;
using Infrastructure.EF;
using ConsoleHelpers;

string DatabaseFile = "../Infrastructure.EF/data/chinook.db";
string OutputDir = "data";
/// <summary>
/// Creates the output directory if it does not exist.
/// </summary>
void CreateOutputDir()
{
	DirectoryInfo info = new DirectoryInfo(OutputDir);
	if (!info.Exists)
	{
		info.Create();
	}
}


/// <summary>
/// Checks if the file's creation time is before the database was last accessed.
/// </summary>
/// <param name="filename">The path to the file.</param>
/// <returns>Returns <c>true</c> if <c>filename</c> was created after the
/// database was last accessed. Returns <c>false</c> otherwise.</returns>
bool IsFresh(string filename)
{
	if (File.GetCreationTime(filename) < File.GetLastAccessTime(DatabaseFile) ||
		!File.Exists(filename))
		return false;
	return true;
}

void SerializeEntityToFile<T>(
	string filename,
	DbSet<T> entitySet,
	DbContext context) where T : class
{
	if (IsFresh(filename))
		return;
	ConsoleState state = new();
	Console.Write("Generating: ");
	Console.ForegroundColor = ConsoleColor.DarkGreen;
	Console.WriteLine(filename);
	state.Restore();
	JsonSerializerOptions options = new JsonSerializerOptions() {
		ReferenceHandler = ReferenceHandler.IgnoreCycles
	};

	using (StreamWriter stream = new(filename))
	{
		stream.Write(JsonSerializer.Serialize(entitySet.ToList()));
	}

	
}

CreateOutputDir();

ChinookContext db = new ChinookContext(DatabaseFile);

SerializeEntityToFile(Path.Combine(OutputDir, "albums.json"), db.Albums, db);
SerializeEntityToFile(Path.Combine(OutputDir, "artists.json"), db.Artists, db);
SerializeEntityToFile(Path.Combine(OutputDir, "customers.json"), db.Customers, db);
SerializeEntityToFile(Path.Combine(OutputDir, "employees.json"), db.Employees, db);
SerializeEntityToFile(Path.Combine(OutputDir, "genres.json"), db.Genres, db);
SerializeEntityToFile(Path.Combine(OutputDir, "invoiceItems.json"), db.InvoiceItems, db);
SerializeEntityToFile(Path.Combine(OutputDir, "invoices.json"), db.Invoices, db);
SerializeEntityToFile(Path.Combine(OutputDir, "mediaTypes.json"), db.MediaTypes, db);
SerializeEntityToFile(Path.Combine(OutputDir, "playlists.json"), db.Playlists, db);
SerializeEntityToFile(Path.Combine(OutputDir, "playlistTracks.json"), db.PlaylistTracks, db);
SerializeEntityToFile(Path.Combine(OutputDir, "tracks.json"), db.Tracks, db);

