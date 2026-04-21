using SpotlightGameJam2025.Components.Tests;


namespace SpotlightGameJam2025;

class Program
{
	[STAThread]
	public static void Main()
	{
		// CardTests.RunAllTests();
		
		using var game = new Game();
		game.Run();
	}
}
