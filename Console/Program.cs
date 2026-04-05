using System;
using System.Text.Json;

using Infrastructure;
using Infrastructure.EF;
using ConsoleHelpers;
using Microsoft.EntityFrameworkCore;

ChinookContext context = new ChinookContext("../Infrastructure/data/chinook.db");

ConsoleState state = new();

// foreach (Album album in context.Albums)
// {
	// Console.ForegroundColor = ConsoleColor.Cyan;
	// Console.Write(album.Title);
	// Console.ForegroundColor = ConsoleColor.White;
	// Console.Write(" : ");
	// Console.ForegroundColor = ConsoleColor.DarkRed;
	// Console.WriteLine(album.Artist.Name);
	// Console.WriteLine(JsonSerializer.Serialize(album));
// }

foreach (var model in context.Model.GetEntityTypes())
{
	
}

state.Restore();
