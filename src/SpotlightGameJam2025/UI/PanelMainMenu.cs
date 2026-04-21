using System.Numerics;
using Foster.Framework;
using Nez.Textures;
using Nez.UI;
using SpotlightGameJam2025.Utilities;
using Image = Nez.UI.Image;


namespace SpotlightGameJam2025.UI;

/// <summary>
/// Main menu panel with scrolling background, game logo, and animated "any button" prompt
/// Features breathing animation effect and handles any key input to start the game
/// </summary>
public class PanelMainMenu : Group {

	private Game _game;
	private Image _logoImage;
	private Image _anyButtonImage;
	
	private Container _logoContainer;
	private Container _anyButtonContainer;
	
	private float _scrollOffset = 0f;
	private float _breathingTime = 0f;
	private const float ScrollSpeed = 20f; // Pixels per second
	private const float BreathingSpeed = 2f; // Cycles per second
	private const float BreathingScale = 0.15f; // Scale variation
	
	public bool AnyKeyPressed { get; private set; }
	
	public PanelMainMenu( Game game ) {
		_game = game;
		
		InitializeUI();
	}
	
	private void InitializeUI() {
		// Create game logo (center-top position)
		CreateGameLogo();
		
		// Create animated "any button" prompt (center-bottom position)
		CreateAnyButtonPrompt();
	}
	
	private void CreateGameLogo() {
		var logoSprite = new Sprite( Assets.Logo );
		logoSprite.Origin = new Vector2( 0.5f, 0.5f );
		_logoImage = new Image( new SpriteDrawable( logoSprite ) );
		
		_logoContainer = new Container();
		_logoContainer.SetElement( _logoImage );
		_logoContainer.SetSize( Assets.Logo.Width, Assets.Logo.Height );
		
		// AddElement( _logoContainer );
	}
	
	private void CreateAnyButtonPrompt() {
		var anyButtonSprite = new Sprite( Assets.AnyButton );
		anyButtonSprite.Origin = new Vector2( 0.5f, 0.5f );
		_anyButtonImage = new Image( new SpriteDrawable( anyButtonSprite ) );
		
		_anyButtonContainer = new Container();
		_anyButtonContainer.SetElement( _anyButtonImage );
		_anyButtonContainer.SetSize( Assets.AnyButton.Width, Assets.AnyButton.Height );
		
		// AddElement( _anyButtonContainer );
	}
	
	public void Tick( float delta ) {

		// Update scrolling background
		_scrollOffset += -ScrollSpeed * delta;
		
		// Update breathing animation
		_breathingTime += delta * BreathingSpeed;
		var breathingScale = 1f + MathF.Sin( _breathingTime * MathF.PI * 2f ) * BreathingScale;
		_anyButtonContainer.SetScale( breathingScale, breathingScale );
		
		// Check for any key input
		CheckForAnyKeyInput();
	}

	public override void Draw( Batcher batcher, float parentAlpha ) {
		base.Draw( batcher, parentAlpha );
		
		if (!IsVisible())
			return;
		
		var translation = new Vector2( 18f, 0f );
		batcher.PushMatrix(
			Matrix3x2.CreateTranslation( -translation ) *
			Matrix3x2.CreateScale( 3.25f, 3.25f ) );
		
		var bgTexture = Assets.Background;
		var sidewallTexture = Assets.SideWall;

		Vector2 position = new Vector2( 0f, 0f );
		Vector2 backgroundSize = new Vector2( 450f, 300f );
		Vector2 backgroundScrollOffset = new Vector2( 0f, _scrollOffset );
		var sideWallLOffset = new Vector2( 18f, -8f );
		var sideWallROffset = new Vector2( -430.5f, 0f );
		Rect area = new Rect( x: position.X, y: position.Y, w: backgroundSize.X, h: backgroundSize.Y );
			
		// Calculate UV offset based on scroll
		var uvOffsetBGX = backgroundScrollOffset.X / bgTexture.Width;
		var uvOffsetBGY = backgroundScrollOffset.Y / bgTexture.Height;
		
		var uvOffsetSWX = backgroundScrollOffset.X / sidewallTexture.Width;
		var uvOffsetSWY = backgroundScrollOffset.Y / sidewallTexture.Height;
	
		// Calculate how many times to repeat the texture
		float tilesBGX = area.Width / bgTexture.Width;
		float tilesBGY = area.Height / bgTexture.Height;
		
		batcher.Quad(
			bgTexture,
			v0: area.TopLeft,
			v1: area.TopRight,
			v2: area.BottomRight,
			v3: area.BottomLeft,
			t0: new Vector2(uvOffsetBGX, uvOffsetBGY),
			t1: new Vector2(uvOffsetBGX + tilesBGX, uvOffsetBGY),
			t2: new Vector2(uvOffsetBGX + tilesBGX, uvOffsetBGY + tilesBGY),
			t3: new Vector2(uvOffsetBGX, uvOffsetBGY + tilesBGY),
			color: Color.White
		);

		area.Size = new Vector2( sidewallTexture.Width, sidewallTexture.Height * 7f );
		area.Position = new Vector2( area.X + sideWallLOffset.X, area.Y + sideWallLOffset.Y );
		
		float tilesSWX = area.Width / sidewallTexture.Width;
		float tilesSWY = area.Height / sidewallTexture.Height;
		
		batcher.Quad(
			sidewallTexture,
			v0: area.TopLeft,
			v1: area.TopRight,
			v2: area.BottomRight,
			v3: area.BottomLeft,
			t0: new Vector2(uvOffsetSWX, uvOffsetSWY),
			t1: new Vector2(uvOffsetSWX + tilesSWX, uvOffsetSWY),
			t2: new Vector2(uvOffsetSWX + tilesSWX, uvOffsetSWY + tilesSWY),
			t3: new Vector2(uvOffsetSWX, uvOffsetSWY + tilesSWY),
			color: Color.White
		);

		batcher.PushMatrix( Matrix3x2.CreateScale( new Vector2( -1f, 1f ) ) );
		
		area.Position = new Vector2( area.X + sideWallROffset.X, area.Y + sideWallROffset.Y );
		batcher.Quad(
			sidewallTexture,
			v0: area.TopLeft,
			v1: area.TopRight,
			v2: area.BottomRight,
			v3: area.BottomLeft,
			t0: new Vector2(uvOffsetSWX, uvOffsetSWY),
			t1: new Vector2(uvOffsetSWX + tilesSWX, uvOffsetSWY),
			t2: new Vector2(uvOffsetSWX + tilesSWX, uvOffsetSWY + tilesSWY),
			t3: new Vector2(uvOffsetSWX, uvOffsetSWY + tilesSWY),
			color: Color.White
		);

		batcher.PopMatrix();
		batcher.PopMatrix();

		batcher.PushMatrix(
			Matrix3x2.CreateTranslation( new Vector2( 83f, 30f ) ) *
			Matrix3x2.CreateScale( new Vector2( 4f, 4f ) ) );
		batcher.Image( Assets.Logo, new Vector2( 0f, 0f ), Color.White );
		batcher.PopMatrix();
		
		batcher.PushMatrix(
			Matrix3x2.CreateTranslation( new Vector2( 240f, 280f ) ) *
			Matrix3x2.CreateScale( new Vector2( 2f, 2f ) ) );
		batcher.Image( Assets.AnyButton, Vector2.Zero, Color.White );
		batcher.PopMatrix();
		
	}

	private void CheckForAnyKeyInput() {
		var input = _game.Input;
		
		// Check keyboard
		if ( input.Keyboard.FirstPressed() != null ) {
			AnyKeyPressed = true;
			return;
		}
		
		// Check controller buttons
		for ( int i = 0; i < input.Controllers.Length; i++ ) {
			var controller = input.Controllers[i];
			if ( controller.Connected && controller.AnyPressed() ) {
				AnyKeyPressed = true;
				return;
			}
		}
		
		// Check mouse buttons
		if ( input.Mouse.LeftPressed ||
			 input.Mouse.RightPressed ||
			 input.Mouse.MiddlePressed ) {
			AnyKeyPressed = true;
		}
	}
	
	internal override void SetStage( Stage stage ) {
		base.SetStage( stage );
		
		var stageWidth = stage.GetWidth();
		var stageHeight = stage.GetHeight();
		
		// Position logo (center-top, slightly above center)
		_logoContainer.SetPosition( 
			stageWidth * 0.5f - Assets.Logo.Width * 0.5f, 
			stageHeight * 0.35f - Assets.Logo.Height * 0.5f
		);
		_logoImage.SetScale( 4f );
		_logoImage.SetPosition( new Vector2( -473.5f, -192.5f ) );
		
		// Position any button prompt (center-bottom, slightly below center)
		_anyButtonContainer.SetPosition( 
			stageWidth * 0.5f - Assets.AnyButton.Width * 0.5f, 
			stageHeight * 0.65f - Assets.AnyButton.Height * 0.5f
		);
		_anyButtonImage.SetScale( 2f );
		_anyButtonImage.SetPosition( new Vector2( -307.5f, -186.5f ) );
	}
	
	/// <summary>
	/// Reset the any key pressed state
	/// </summary>
	public void ResetInput() {
		AnyKeyPressed = false;
	}
	
}
