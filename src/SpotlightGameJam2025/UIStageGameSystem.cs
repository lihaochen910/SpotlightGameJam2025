using Foster.Framework;
using Nez.UI;
using SpotlightGameJam2025.UI;


namespace SpotlightGameJam2025;

public sealed class UIStageGameSystem : GameSystemBase {

	public Stage Stage { get; private set; }

	public Group MenuLayer { get; private set; }
	public Group WorldLayer { get; private set; }
	public Group HUDLayer { get; private set; }
	public Group OverlayLayer { get; private set; }
	public Group TopLayer { get; private set; }

	private readonly WidgetFadeLayer _widgetFadeLayer;

	public UIStageGameSystem( IServiceRegistry registry ) : base( registry ) {
		Visible = true;
		DrawOrder = 1;
		
		Stage = new Stage();
		
		var menuContainer = new Group();
		menuContainer.FillParent = true;
		menuContainer.SetTouchable( Touchable.ChildrenOnly );
		Stage.AddElement( menuContainer );
		MenuLayer = menuContainer;
		
		var worldUIContainer = new Group();
		worldUIContainer.SetTouchable( Touchable.Disabled );
		Stage.AddElement( worldUIContainer );
		WorldLayer = worldUIContainer;
		
		var hudContainer = new Group();
		hudContainer.FillParent = true;
		hudContainer.SetTouchable( Touchable.ChildrenOnly );
		Stage.AddElement( hudContainer );
		HUDLayer = hudContainer;
		
		var overlayContainer = new Group();
		overlayContainer.FillParent = true;
		overlayContainer.SetTouchable( Touchable.ChildrenOnly );
		Stage.AddElement( overlayContainer );
		OverlayLayer = overlayContainer;
		
		var topLayerContainer = new Group();
		topLayerContainer.FillParent = true;
		topLayerContainer.SetTouchable( Touchable.ChildrenOnly );
		Stage.AddElement( topLayerContainer );
		TopLayer = topLayerContainer;

		_widgetFadeLayer = new WidgetFadeLayer();
		_widgetFadeLayer.FillParent = true;
		topLayerContainer.AddElement( _widgetFadeLayer );
	}
	
	public override void Update( GameTime gameTime ) {
		Stage.IsFullScreen = Game.Window.Fullscreen;
		Stage.Update();
		
		// Update fade layer animation
		_widgetFadeLayer.Tick( (float)gameTime.Elapsed.TotalSeconds );
	}

	public override void Draw( GameTime gameTime ) {
		Stage.Render( Game.Batcher );
	}

	#region Fade Layer API
	
	/// <summary>
	/// Fade to a specific color over time
	/// </summary>
	/// <param name="color">Target color</param>
	/// <param name="duration">Duration in seconds</param>
	/// <param name="onComplete">Optional callback when fade completes</param>
	public void FadeTo( Color color, float duration, System.Action onComplete = null ) {
		_widgetFadeLayer.FadeTo( color, duration, onComplete );
	}

	/// <summary>
	/// Fade out to transparent
	/// </summary>
	/// <param name="duration">Duration in seconds</param>
	/// <param name="onComplete">Optional callback when fade completes</param>
	public void FadeOut( float duration, System.Action onComplete = null ) {
		_widgetFadeLayer.FadeOut( duration, onComplete );
	}

	/// <summary>
	/// Fade in from transparent to a color (default: black)
	/// </summary>
	/// <param name="duration">Duration in seconds</param>
	/// <param name="color">Target color (default: black)</param>
	/// <param name="onComplete">Optional callback when fade completes</param>
	public void FadeIn( float duration, Color? color = null, System.Action onComplete = null ) {
		_widgetFadeLayer.FadeIn( duration, color, onComplete );
	}

	/// <summary>
	/// Immediately set the fade layer color without animation
	/// </summary>
	/// <param name="color">The color to set</param>
	public void SetFadeColor( Color color ) {
		_widgetFadeLayer.SetColor( color );
	}

	/// <summary>
	/// Stop the current fade animation
	/// </summary>
	public void StopFade() {
		_widgetFadeLayer.StopFade();
	}

	/// <summary>
	/// Check if currently fading
	/// </summary>
	public bool IsFading => _widgetFadeLayer.IsFading;

	/// <summary>
	/// Get the current fade color
	/// </summary>
	public Color CurrentFadeColor => _widgetFadeLayer.CurrentColor;
	
	#endregion
	
}
