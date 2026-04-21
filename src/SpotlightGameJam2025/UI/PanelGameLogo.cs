using System.Numerics;
using Foster.Framework;
using Nez.Textures;
using Nez.UI;
using Image = Nez.UI.Image;


namespace SpotlightGameJam2025.UI;

/// <summary>
/// Panel displaying game logo with "A game made with Foster" text and Foster logo image
/// Designed for 1280x720 render resolution with clear visibility
/// </summary>
public class PanelGameLogo : Group {
	
	private Label _gameText;
	private Image _fosterLogoImage;
	private Container _logoContainer;
	
	public PanelGameLogo() {
		InitializeUI();
	}
	
	private void InitializeUI() {
		// Create "A game made with" text label
		_gameText = new Label( "A game made with", new LabelStyle {
			Font = Assets.PixelFont,
			FontColor = Color.White,
			FontScale = 3f  // Scale up for 1280x720 resolution clarity
		} );
		_gameText.SetAlignment( Align.Center );
		
		// Create Foster logo image
		var fosterSprite = new Sprite( Assets.FosterLogo );
		fosterSprite.Origin = new Vector2( 0.5f, 0.5f ); // Center origin
		_fosterLogoImage = new Image( new SpriteDrawable( fosterSprite ) );
		
		// Container for logo to control positioning
		_logoContainer = new Container();
		_logoContainer.SetElement( _fosterLogoImage );
		_logoContainer.SetSize( Assets.FosterLogo.Width, Assets.FosterLogo.Height );
		
		// Add elements to group
		AddElement( _gameText );
		AddElement( _logoContainer );
	}
	
	internal override void SetStage( Stage stage ) {
		base.SetStage( stage );
		
		// Position elements for center screen display (1280x720 resolution)
		var stageWidth = stage.GetWidth();
		var stageHeight = stage.GetHeight();
		
		// Center the text horizontally, position it above the logo
		_gameText.SetPosition( 
			420f, stageHeight / 2f
		);
		
		// Center the logo horizontally, position it below the text
		_logoContainer.SetPosition( 
			856f, stageHeight / 2f
		);
	}
	
}
