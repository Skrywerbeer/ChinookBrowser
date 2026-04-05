using System.Text.Json;
using Microsoft.Build.Utilities;
using Task = Microsoft.Build.Utilities.Task;

// using Chinook.Models;

namespace Infrastructure.tasks;

public class SerializeDatabaseTask : Task
{
	public string OutputDir { get; set; }
	private readonly string DatabaseFile = "../data/chinook.db";
	
	public override bool Execute()
	{
		return true;
	}
}