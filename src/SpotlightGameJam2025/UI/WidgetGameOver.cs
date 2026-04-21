using System.Numerics;
using Foster.Framework;
using Nez.UI;
using Image = Nez.UI.Image;


namespace SpotlightGameJam2025.UI;

/// <summary>
/// GameOver界面，带有一个全黑色的背景
/// 在屏幕中间偏上一点的位置显示Label: GameOver
/// 接着下面显示："你死了"
/// 接着下面显示统计信息：最高高度：{xxx}m (高度信息从PlatformHeight组件上拿取)
/// 接着下面显示水平排布的两个按钮：重新开始游戏和返回主菜单，按钮样式使用_buttonStyle
/// </summary>
public class WidgetGameOver : Group {

	private readonly TextButtonStyle _buttonStyle;
	private Image _backgroundOverlay;
	private Label _gameOverLabel;
	private Label _deathLabel;
	private Label _statsLabel;
	private TextButton _restartButton;
	private TextButton _mainMenuButton;
	private HorizontalGroup _buttonGroup;
	
	/// <summary>
	/// Event triggered when restart button is clicked
	/// </summary>
	public event System.Action? OnRestartClicked;
	
	/// <summary>
	/// Event triggered when main menu button is clicked
	/// </summary>
	public event System.Action? OnMainMenuClicked;

	public WidgetGameOver() {
		_buttonStyle = new TextButtonStyle(new PrimitiveDrawable(new Color(78, 91, 98), 10f),
			new PrimitiveDrawable(new Color(244, 23, 135)), new PrimitiveDrawable(new Color(168, 207, 115)))
		{
			DownFontColor = Color.Black
		};
		
		SetTouchable( Touchable.Enabled );
		FillParent = true;
		
		InitializeUI();
	}

	internal override void SetStage( Stage stage ) {
		base.SetStage( stage );
		
		_buttonGroup.SetScale( 2f );
		_restartButton.SetSize( 200f, 50f );
		_restartButton.SetHeight( 20f );
		_mainMenuButton.SetSize( 200f, 50f );
		_mainMenuButton.SetHeight( 20f );
		
		GetStage().SetGamepadFocusElement( _restartButton );
	}

	private void InitializeUI() {
		// Create full-screen black background
		var backgroundDrawable = new PrimitiveDrawable();
		backgroundDrawable.Color = new Color( 0, 0, 0, 220 );
		_backgroundOverlay = new Image( backgroundDrawable );
		_backgroundOverlay.FillParent = true;
		AddElement( _backgroundOverlay );
		
		// Create "Game Over" label
		_gameOverLabel = new Label( "Game Over", new LabelStyle {
			Font = Assets.PixelFont,
			FontColor = Color.Red,
			FontScale = 4f
		} );
		_gameOverLabel.SetAlignment( Align.Center );
		_gameOverLabel.SetPosition( 640f, 200f ); // Center horizontally, upper part
		AddElement( _gameOverLabel );
		
		// Create "你死了" label
		_deathLabel = new Label( "你死了", new LabelStyle {
			Font = Assets.PixelFont,
			FontColor = Color.White,
			FontScale = 2f
		} );
		_deathLabel.SetAlignment( Align.Center );
		_deathLabel.SetPosition( 640f, 280f );
		AddElement( _deathLabel );
		
		// Create statistics label (will be updated with actual height)
		_statsLabel = new Label( "最高高度：0m", new LabelStyle {
			Font = Assets.PixelFont,
			FontColor = Color.Yellow,
			FontScale = 1.5f
		} );
		_statsLabel.SetAlignment( Align.Center );
		_statsLabel.SetPosition( 640f, 340f );
		AddElement( _statsLabel );
		
		// Create button group for horizontal layout
		_buttonGroup = new HorizontalGroup();
		_buttonGroup.SetSpacing( 50f ); // Space between buttons
		
		// Create restart button
		_restartButton = new TextButton( "重新开始游戏", _buttonStyle );
		_restartButton.OnClicked += _ => OnRestartClicked?.Invoke();
		_buttonGroup.AddElement( _restartButton );
		
		// Create main menu button
		_mainMenuButton = new TextButton( "返回主菜单", _buttonStyle );
		_mainMenuButton.OnClicked += _ => OnMainMenuClicked?.Invoke();
		_buttonGroup.AddElement( _mainMenuButton );
		
		// Position button group
		_buttonGroup.SetPosition( 415f, 420f ); // Center horizontally, lower part
		AddElement( _buttonGroup );
	}
	
	/// <summary>
	/// Update the statistics display with the maximum height reached
	/// </summary>
	/// <param name="maxHeight">Maximum height in meters</param>
	public void UpdateStats( float maxHeight ) {
		_statsLabel.SetText( $"最高高度：{maxHeight:F1}m" );
	}

}
