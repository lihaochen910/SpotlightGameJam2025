using System.Numerics;
using Foster.Framework;
using Nez.Textures;


namespace SpotlightGameJam2025;

public static class Assets
{
	private const string assetsFolderName = "Content";
	private static string? path = null;
	
	public static SpriteFont? Font { get; private set; }
	public static SpriteFont? PixelFont { get; private set; }
	public static Texture PixelTexture { get; private set; }
	
	/// <summary>
	/// A sprite used to draw rectangles, lines, circles, etc. 
	/// Will be generated at startup, but you can replace this with a sprite from your atlas to reduce texture swaps.
	/// Should be a 1x1 white pixel
	/// </summary>
	public static Sprite PixelSprite { get; private set; }
	public static Texture? Atlas { get; private set; }

	public static Texture FosterLogo { get; private set; }
	public static Texture Background { get; private set; }
	public static Texture SideWall { get; private set; }
	public static Texture Platform { get; private set; }
	public static Texture Card { get; private set; }
	public static Texture Logo { get; private set; }
	public static Texture AnyButton { get; private set; }
	public static Material MatSpriteNoiseAnimated { get; private set; }
	public static Material MatSpriteCompressionFX { get; private set; }

	public static readonly Dictionary<string, AseSprite> Sprites = new();
	// public static readonly Dictionary<string, Tileset> Tilesets = new();
	public static readonly Dictionary<string, Subtexture> Subtextures = new();
	public static string AssetsPath
	{
		get
		{
			// during development we search up from the build directory to find the Assets folder
			// (instead of copying all the Assets to the build directory).
			if (path == null)
			{
				var up = "";
				#if RELEASE
				up = AppDomain.CurrentDomain.BaseDirectory;
				#endif
				while (!Directory.Exists(Path.Join(up, assetsFolderName)) && up.Length < 10)
					up = Path.Join(up, "..");
				path = Path.Join(up, assetsFolderName);
			}

			return path ?? throw new Exception("Unable to find Assets path");
		}
	}

	public static void Load(GraphicsDevice gfx) {
		PixelTexture = new Texture(gfx, width: 1, height: 1, TextureFormat.Color, "PixelTexture");
		PixelSprite = new Sprite( PixelTexture );
		
		var spritesPath = Path.Join(AssetsPath, "Sprites");
		// var tilesetsPath = Path.Join(AssetsPath, "Tilesets");
		var spriteFiles = new Dictionary<string, Aseprite>();
		// var tilesetFiles = new Dictionary<string, Aseprite>();

		// load main font file
		// Font = new SpriteFont(gfx, Path.Join(AssetsPath, "Fonts", "FOT-NewRodinPro.otf"), 24);
		PixelFont = new SpriteFont(gfx, Path.Join(AssetsPath, "Fonts", "zpix.ttf"), 12);
		// Font.LineGap = 4;
		
		// shader
		MatSpriteNoiseAnimated = LoadShaderEffect( gfx, "SpriteNoiseAnimated", 0, 1, 1, 1 );
		MatSpriteCompressionFX = LoadShaderEffect( gfx, "SpriteCompressionFX", 0, 1, 1, 1 );
		
		// textures
		FosterLogo = new Texture( gfx, new Image( Path.Join( AssetsPath, "Foster.png" ) ) );
		Background = new Texture( gfx, new Image( Path.Join( spritesPath, "background", "backwall.png" ) ) );
		SideWall = new Texture( gfx, new Image( Path.Join( spritesPath, "background", "sidewall.png" ) ) );
		Platform = new Texture( gfx, new Image( Path.Join( spritesPath, "background", "platform.png" ) ) );
		Card = new Texture( gfx, new Image( Path.Join( spritesPath, "card", "card_03.png" ) ) );
		Logo = new Texture( gfx, new Image( Path.Join( spritesPath, "logo.png" ) ) );
		AnyButton = new Texture( gfx, new Image( Path.Join( spritesPath, "any_button.png" ) ) );

		// get sprite files
		foreach (var file in Directory.EnumerateFiles(spritesPath, "*.ase", SearchOption.AllDirectories))
		{
			var name = Path.ChangeExtension(Path.GetRelativePath(spritesPath, file), null);
			name = name.Replace( '\\', '/' );
			var ase = new Aseprite(file);
			if (ase.Frames.Length > 0)
				spriteFiles.Add(name, ase);
		}

		// // get tileset files
		// foreach (var file in Directory.EnumerateFiles(tilesetsPath, "*.ase", SearchOption.AllDirectories))
		// {
		// 	var name = Path.ChangeExtension(Path.GetRelativePath(tilesetsPath, file), null);
		// 	var ase = new Aseprite(file);
		// 	if (ase.Frames.Length > 0)
		// 		tilesetFiles.Add(name, ase);
		// }

		// pack all the sprites & tilesets
		Packer.Output output;
		{
			var packer = new Packer();

			foreach (var (name, ase) in spriteFiles)
			{
				var frames = ase.RenderAllFrames();
				for (int i = 0; i < frames.Length; i ++)
					packer.Add($"{name}/{i}", frames[i]);
			}

			// foreach (var (name, ase) in tilesetFiles)
			// {
			// 	var image = ase.RenderFrame(0);
			// 	var columns = image.Width / Game.TileSize;
			// 	var rows = image.Height / Game.TileSize;
			//
			// 	for (var x = 0; x < columns; x ++)
			// 		for (var y = 0; y < rows; y ++)
			// 			packer.Add($"tilesets/{name}{x}x{y}", image, new RectInt(x, y, 1, 1) * Game.TileSize);
			// }

			output = packer.Pack();
		}
		
		// Debug
		// for ( var i = 0; i < output.Pages.Count; i++ ) {
		// 	using ( var stream = File.Create( $"Content/Atlas/atlas_{i}.png" ) ) {
		// 		output.Pages[ i ].WritePng( stream );
		// 		stream.Flush();
		// 	}
		// }
		
		// create texture file
		Atlas = new Texture(gfx, output.Pages[0], name: "Atlas");

		// create subtextures
		foreach (var it in output.Entries)
			Subtextures.Add(it.Name, new Subtexture(Atlas, it.Source, it.Frame));

		// create sprite assets
		foreach (var (name, ase) in spriteFiles)
		{
			// find origin
			Vector2 origin = Vector2.Zero;
			if (ase.Slices.Count > 0 && ase.Slices[0].Keys.Length > 0 && ase.Slices[0].Keys[0].Pivot.HasValue)
				origin = ase.Slices[0].Keys[0].Pivot!.Value;

			var sprite = new AseSprite(name, origin);

			// add frames
			for (var i = 0; i < ase.Frames.Length; i ++)
				sprite.Frames.Add(new(GetSubtexture($"{name}/{i}"), ase.Frames[i].Duration / 1000.0f, i));

			// add animations
			foreach (var tag in ase.Tags)
			{
				if (!string.IsNullOrEmpty(tag.Name))
					sprite.AddAnimation(tag.Name, tag.From, tag.To - tag.From + 1);
			}

			Sprites.Add(name, sprite);
		}

		// // create tileset assets
		// foreach (var (name, ase) in tilesetFiles)
		// {
		// 	var columns = ase.Width / Game.TileSize;
		// 	var rows = ase.Height / Game.TileSize;
		// 	var tileset = new Tileset(name, columns, rows);
		//
		// 	for (int x = 0; x < columns; x ++)
		// 		for (int y = 0; y < rows; y ++)
		// 			tileset.Tiles[x + y * columns] = GetSubtexture($"tilesets/{name}{x}x{y}");
		//
		// 	Tilesets.Add(name, tileset);
		// }
		
	}

	public static void Unload()
	{
		Atlas?.Dispose();
		Atlas = null;
		Font = null;

		Sprites.Clear();
		// Tilesets.Clear();
		Subtextures.Clear();
		// Rooms.Clear();
	}

	public static AseSprite? GetSprite(string name)
	{
		if (Sprites.TryGetValue(name, out var value))
			return value;
		return null;
	}

	// public static Tileset? GetTileset(string name)
	// {
	// 	if (Tilesets.TryGetValue(name, out var value))
	// 		return value;
	// 	return null;
	// }
	
	public static Subtexture GetSubtexture(string name)
	{
		if (Subtextures.TryGetValue(name, out var value))
			return value;
		return new();
	}

	public static Material LoadShaderEffect( GraphicsDevice gfx, string name, int vertSamplers, int vertUniformBuffers, int fragSamplers, int fragUniformBuffers ) {
		var ext = gfx.Driver.GetShaderExtension();
		return new Material(
			vertexShader: new(gfx, new(
					Stage: ShaderStage.Vertex,
					Code: Calc.ReadEmbeddedBytes(typeof(Assets).Assembly, $"{name}.vertex.{ext}"),
					SamplerCount: vertSamplers,
					UniformBufferCount: vertUniformBuffers,
					EntryPoint: "vertex_main"
				), $"{name}Vertex"),
			fragmentShader: new(gfx, new(
					Stage: ShaderStage.Fragment,
					Code: Calc.ReadEmbeddedBytes(typeof(Assets).Assembly, $"{name}.fragment.{ext}"),
					SamplerCount: fragSamplers,
					UniformBufferCount: fragUniformBuffers,
					EntryPoint: "fragment_main"
				), $"{name}Fragment")
		);
	}

}