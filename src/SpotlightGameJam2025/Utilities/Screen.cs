using System.Numerics;


namespace SpotlightGameJam2025;

public static class Screen
{
	private static Game _game;

	internal static void Initialize(Game game) => _game = game;

	/// <summary>
	/// Gets the width of the render target screen
	/// </summary>
	public static int Width => _game.Screen.Width;

	/// <summary>
	/// Gets the height of the render target screen
	/// </summary>
	public static int Height => _game.Screen.Height;

	/// <summary>
	/// Gets the window width in pixels
	/// </summary>
	public static int WindowWidth => _game.Window.WidthInPixels;

	/// <summary>
	/// Gets the window height in pixels
	/// </summary>
	public static int WindowHeight => _game.Window.HeightInPixels;

	/// <summary>
	/// Gets the screen's size as a Vector2
	/// </summary>
	public static Vector2 Size => new Vector2(Width, Height);

	/// <summary>
	/// Gets the screen's center
	/// </summary>
	public static Vector2 Center => new Vector2(Width / 2, Height / 2);

	/// <summary>
	/// Gets or sets whether the game is in fullscreen mode
	/// </summary>
	public static bool IsFullscreen
	{
		get => _game.Window.Fullscreen;
		set => _game.Window.Fullscreen = value;
	}

	// public static void ApplyChanges() => _graphicsManager.ApplyChanges();

	// /// <summary>
	// /// sets the preferredBackBuffer then applies the changes
	// /// </summary>
	// /// <param name="width">Width.</param>
	// /// <param name="height">Height.</param>
	// public static void SetSize(int width, int height)
	// {
	// 	PreferredBackBufferWidth = width;
	// 	PreferredBackBufferHeight = height;
	// 	ApplyChanges();
	// }
}
	