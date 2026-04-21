using Foster.Framework;
using Nez.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025.UI;

/// <summary>
/// A fade layer widget for transitioning between scenes or creating fade effects
/// </summary>
public class WidgetFadeLayer : Element {

	private Color _fromColor;
	private Color _toColor;
	private Color _currentColor;
	private float _duration;
	private float _elapsed;
	private bool _isFading;
	private System.Action _onComplete;

	public WidgetFadeLayer() {
		_currentColor = Color.Transparent;
		_isFading = false;
		SetTouchable( Touchable.Disabled ); // Don't block touch events by default
	}

	/// <summary>
	/// Start a fade transition from current color to target color
	/// </summary>
	/// <param name="targetColor">The color to fade to</param>
	/// <param name="duration">Duration of the fade in seconds</param>
	/// <param name="onComplete">Optional callback when fade completes</param>
	public void FadeTo( Color targetColor, float duration, System.Action onComplete = null ) {
		_fromColor = _currentColor;
		_toColor = targetColor;
		_duration = duration;
		_elapsed = 0f;
		_isFading = true;
		_onComplete = onComplete;

		// Block touch events during fade if target color has any opacity
		SetTouchable( targetColor.A > 0 ? Touchable.Enabled : Touchable.Disabled );
	}

	/// <summary>
	/// Fade from current color to transparent
	/// </summary>
	/// <param name="duration">Duration of the fade in seconds</param>
	/// <param name="onComplete">Optional callback when fade completes</param>
	public void FadeOut( float duration, System.Action onComplete = null ) {
		FadeTo( Color.Transparent, duration, onComplete );
	}

	/// <summary>
	/// Fade from transparent to specified color (default: black)
	/// </summary>
	/// <param name="duration">Duration of the fade in seconds</param>
	/// <param name="targetColor">The color to fade to (default: black)</param>
	/// <param name="onComplete">Optional callback when fade completes</param>
	public void FadeIn( float duration, Color? targetColor = null, System.Action onComplete = null ) {
		var color = targetColor ?? Color.Black;
		_currentColor = Color.Transparent;
		FadeTo( color, duration, onComplete );
	}

	/// <summary>
	/// Immediately set the color without animation
	/// </summary>
	/// <param name="color">The color to set</param>
	public void SetColor( Color color ) {
		_currentColor = color;
		_isFading = false;
		SetTouchable( color.A > 0 ? Touchable.Enabled : Touchable.Disabled );
	}

	/// <summary>
	/// Stop the current fade animation
	/// </summary>
	public void StopFade() {
		_isFading = false;
		_onComplete = null;
	}

	/// <summary>
	/// Check if currently fading
	/// </summary>
	public bool IsFading => _isFading;

	/// <summary>
	/// Get the current fade color
	/// </summary>
	public Color CurrentColor => _currentColor;

	/// <summary>
	/// Update the fade animation
	/// </summary>
	/// <param name="deltaTime">Time elapsed since last update in seconds</param>
	public void Tick( float deltaTime ) {
		if ( !_isFading )
			return;

		_elapsed += deltaTime;

		if ( _elapsed >= _duration ) {
			// Fade complete
			_currentColor = _toColor;
			_isFading = false;
			SetTouchable( _currentColor.A > 0 ? Touchable.Enabled : Touchable.Disabled );

			var callback = _onComplete;
			_onComplete = null;
			callback?.Invoke();
		} else {
			// Interpolate color
			float t = _elapsed / _duration;
			_currentColor = Color.Lerp( _fromColor, _toColor, t );
		}
	}

	public override void Draw( Batcher batcher, float parentAlpha ) {
		base.Draw( batcher, parentAlpha );

		// Only draw if there's any opacity 
		if ( _currentColor.A == 0 )
			return;

		// Draw a full-screen colored rectangle
		var finalColor = _currentColor;
		if ( parentAlpha < 1f ) {
			finalColor = new Color(
				_currentColor.R,
				_currentColor.G,
				_currentColor.B,
				(byte)(_currentColor.A * parentAlpha)
			);
		}

		batcher.Rect( x, y, width, height, finalColor );
	}

}
