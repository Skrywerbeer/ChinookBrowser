using System;

namespace ConsoleHelpers;

public class ConsoleState
{
	public ConsoleColor Foreground { get; set; }
	public ConsoleColor Background { get; set; }

	public ConsoleState()
	{
		Foreground = Console.ForegroundColor;
		Background = Console.BackgroundColor;
	}
	
	~ConsoleState()
	{
		Restore();
	}

	public void Restore()
	{
		Console.ForegroundColor = Foreground;
		Console.BackgroundColor = Background;
	}
	
}