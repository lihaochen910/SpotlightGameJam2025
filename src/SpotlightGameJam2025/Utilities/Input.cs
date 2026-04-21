using System.Numerics;
using System.Runtime.CompilerServices;
using Foster.Framework;


namespace SpotlightGameJam2025;

public static class Input
{

	public const float DEFAULT_DEADZONE = 0.1f;

	private static Foster.Framework.Input _input;
	internal static Vector2 _resolutionScale;
	internal static Point2 _resolutionOffset;
	static KeyboardState _previousKbState;
	static KeyboardState _currentKbState;
	static MouseState _previousMouseState;
	static MouseState _currentMouseState;
	
	/// <summary>
	/// set by the Scene and used to scale mouse input for cases where the Scene render target is a different size
	/// than the backbuffer. This situation basically results in mouse coordinates in screen space instead of
	/// in the render target coordinate system;
	/// </summary>
	public static Vector2 ResolutionScale => _resolutionScale;

	/// <summary>
	/// set by the Scene and used to get mouse input from raw screen coordinates to render target coordinates. Any
	/// SceneResolutionPolicy that can result in letterboxing could potentially have an offset (basically, the
	/// letterbox portion of the render).
	/// </summary>
	/// <returns></returns>
	public static Vector2 ResolutionOffset => new Vector2( _resolutionOffset.X, _resolutionOffset.Y );

	public static ControllerState[] GamePads => _input.Controllers;

	public static void Initialize( Foster.Framework.Input input ) {
		_input = input;
		_previousKbState = input.LastState.Keyboard;
		_currentKbState = input.Keyboard;

		_previousMouseState = input.LastState.Mouse;
		_currentMouseState = input.Mouse;
	}


	public static void Update( Foster.Framework.Input input )
	{
		_previousKbState = input.LastState.Keyboard;
		_currentKbState = input.Keyboard;

		_previousMouseState = input.LastState.Mouse;
		_currentMouseState = input.Mouse;
		
		// _previousKbState = _currentKbState;
		// _currentKbState = Keyboard.GetState();
		//
		// _previousMouseState = _currentMouseState;
		// _currentMouseState = Mouse.GetState();

		// for (var i = 0; i < _maxSupportedGamePads; i++)
		// 	GamePads[i].Update();
		//
		// for (var i = 0; i < _virtualInputs.Length; i++)
		// 	_virtualInputs.Buffer[i].Update();
	}

	/// <summary>
	/// this takes into account the SceneResolutionPolicy and returns the value scaled to the RenderTargets coordinates
	/// </summary>
	/// <value>The scaled position.</value>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 ScaledPosition(Vector2 position)
	{
		var scaledPos = new Vector2(position.X - _resolutionOffset.X, position.Y - _resolutionOffset.Y);
		return scaledPos * _resolutionScale;
	}

	/// <summary>
	/// to be used with great care! This lets you override the current MouseState. This is useful
	/// when the Nez render is embedded in a larger window so that mouse coordinates can be translated
	/// to Nez space from the outer window coordinates and for simulating mouse input.
	/// </summary>
	/// <param name="state"></param>
	public static void SetCurrentMouseState(MouseState state)
	{
		_currentMouseState = state;
	}

	/// <summary>
	/// useful for simulating mouse input
	/// </summary>
	/// <param name="state"></param>
	public static void SetPreviousMouseState(MouseState state)
	{
		_previousMouseState = state;
	}
	
	/// <summary>
	/// useful for simulating keyboard input
	/// </summary>
	/// <param name="state">State.</param>
	public static void SetCurrentKeyboardState(KeyboardState state)
	{
		_currentKbState = state;
	}
	
	/// <summary>
	/// useful for simulating keyboard input
	/// </summary>
	/// <param name="state">State.</param>
	public static void SetPreviousKeyboardState(KeyboardState state)
	{
		_previousKbState = state;
	}

	#region Keyboard

	/// <summary>
	/// returns the previous KeyboardState from the last frame
	/// </summary>
	/// <value></value>
	public static KeyboardState PreviousKeyboardState => _previousKbState;

	/// <summary>
	/// returns the KeyboardState from this frame
	/// </summary>
	/// <value></value>
	public static KeyboardState CurrentKeyboardState => _currentKbState;


	/// <summary>
	/// only true if down this frame and not down the previous frame
	/// </summary>
	/// <returns><c>true</c>, if key pressed was gotten, <c>false</c> otherwise.</returns>
	public static bool IsKeyPressed(Keys key)
	{
		return _currentKbState.Down(key) && !_previousKbState.Down(key);
	}


	/// <summary>
	/// true the entire time the key is down
	/// </summary>
	/// <returns><c>true</c>, if key down was gotten, <c>false</c> otherwise.</returns>
	public static bool IsKeyDown(Keys key)
	{
		return _currentKbState.Down(key);
	}


	/// <summary>
	/// true only the frame the key is released
	/// </summary>
	/// <returns><c>true</c>, if key up was gotten, <c>false</c> otherwise.</returns>
	public static bool IsKeyReleased(Keys key)
	{
		return !_currentKbState.Down(key) && _previousKbState.Down(key);
	}


	/// <summary>
	/// only true if one of the keys is down this frame
	/// </summary>
	/// <returns><c>true</c>, if key pressed was gotten, <c>false</c> otherwise.</returns>
	public static bool IsKeyPressed(Keys keyA, Keys keyB)
	{
		return IsKeyPressed(keyA) || IsKeyPressed(keyB);
	}


	/// <summary>
	/// true while either of the keys are down
	/// </summary>
	/// <returns><c>true</c>, if key down was gotten, <c>false</c> otherwise.</returns>
	public static bool IsKeyDown(Keys keyA, Keys keyB)
	{
		return IsKeyDown(keyA) || IsKeyDown(keyB);
	}


	/// <summary>
	/// true only the frame one of the keys are released
	/// </summary>
	/// <returns><c>true</c>, if key up was gotten, <c>false</c> otherwise.</returns>
	public static bool IsKeyReleased(Keys keyA, Keys keyB)
	{
		return IsKeyReleased(keyA) || IsKeyReleased(keyB);
	}
	
	public static bool IsShiftDown()
	{
		return IsKeyDown(Keys.LeftShift) || IsKeyDown(Keys.RightShift);
	}


	public static bool IsAltDown()
	{
		return IsKeyDown(Keys.LeftAlt) || IsKeyDown(Keys.RightAlt);
	}


	public static bool IsControlDown()
	{
		if (OperatingSystem.IsMacOS())
			return Input.IsKeyDown(Keys.LeftOS) || Input.IsKeyDown(Keys.RightOS);

		return Input.IsKeyDown(Keys.LeftControl) || Input.IsKeyDown(Keys.RightControl);
	}

	#endregion


	#region Mouse

	/// <summary>
	/// returns the previous mouse state. Use with caution as it only contains raw data and does not take camera scaling into affect like
	/// Input.mousePosition does.
	/// </summary>
	/// <value>The state of the previous mouse.</value>
	public static MouseState PreviousMouseState => _previousMouseState;

	/// <summary>
	/// returns the current mouse state. Use with caution as it only contains raw data and does not take camera scaling into affect like
	/// Input.mousePosition does.
	/// </summary>
	public static MouseState CurrentMouseState => _currentMouseState;

	/// <summary>
	/// only true if down this frame
	/// </summary>
	public static bool LeftMouseButtonPressed => _currentMouseState.LeftPressed;

	/// <summary>
	/// true while the button is down
	/// </summary>
	public static bool LeftMouseButtonDown => _currentMouseState.LeftDown;

	/// <summary>
	/// true only the frame the button is released
	/// </summary>
	public static bool LeftMouseButtonReleased => _currentMouseState.LeftReleased;

	/// <summary>
	/// only true if pressed this frame
	/// </summary>
	public static bool RightMouseButtonPressed => _currentMouseState.RightPressed;

	/// <summary>
	/// true while the button is down
	/// </summary>
	public static bool RightMouseButtonDown => _currentMouseState.RightDown;

	/// <summary>
	/// true only the frame the button is released
	/// </summary>
	public static bool RightMouseButtonReleased => _currentMouseState.RightReleased;

	/// <summary>
	/// only true if down this frame
	/// </summary>
	public static bool MiddleMouseButtonPressed => _currentMouseState.MiddlePressed;

	/// <summary>
	/// true while the button is down
	/// </summary>
	public static bool MiddleMouseButtonDown => _currentMouseState.MiddleDown;

	/// <summary>
	/// true only the frame the button is released
	/// </summary>
	public static bool MiddleMouseButtonReleased => _currentMouseState.MiddleReleased;

	// /// <summary>
	// /// only true if down this frame
	// /// </summary>
	// public static bool FirstExtendedMouseButtonPressed =>
	// 	_currentMouseState.XButton1 == ButtonState.Pressed &&
	// 	_previousMouseState.XButton1 == ButtonState.Released;
	//
	// /// <summary>
	// /// true while the button is down
	// /// </summary>
	// public static bool FirstExtendedMouseButtonDown => _currentMouseState.XButton1 == ButtonState.Pressed;
	//
	// /// <summary>
	// /// true only the frame the button is released
	// /// </summary>
	// public static bool FirstExtendedMouseButtonReleased =>
	// 	_currentMouseState.XButton1 == ButtonState.Released &&
	// 	_previousMouseState.XButton1 == ButtonState.Pressed;
	//
	// /// <summary>
	// /// only true if down this frame
	// /// </summary>
	// public static bool SecondExtendedMouseButtonPressed =>
	// 	_currentMouseState.XButton2 == ButtonState.Pressed &&
	// 	_previousMouseState.XButton2 == ButtonState.Released;
	//
	// /// <summary>
	// /// true while the button is down
	// /// </summary>
	// public static bool SecondExtendedMouseButtonDown => _currentMouseState.XButton2 == ButtonState.Pressed;
	//
	// /// <summary>
	// /// true only the frame the button is released
	// /// </summary>
	// public static bool SecondExtendedMouseButtonReleased =>
	// 	_currentMouseState.XButton2 == ButtonState.Released &&
	// 	_previousMouseState.XButton2 == ButtonState.Pressed;

	/// <summary>
	/// gets the raw ScrollWheelValue
	/// </summary>
	/// <value>The mouse wheel.</value>
	public static Vector2 MouseWheel => _currentMouseState.Wheel;

	/// <summary>
	/// gets the delta ScrollWheelValue
	/// </summary>
	/// <value>The mouse wheel delta.</value>
	public static Vector2 MouseWheelDelta => _currentMouseState.Wheel - _previousMouseState.Wheel;

	/// <summary>
	/// unscaled mouse position. This is the actual screen space value
	/// </summary>
	/// <value>The raw mouse position.</value>
	public static Vector2 RawMousePosition => _currentMouseState.Position;

	/// <summary>
	/// alias for scaledMousePosition
	/// </summary>
	/// <value>The mouse position.</value>
	public static Vector2 MousePosition => ScaledMousePosition;

	/// <summary>
	/// this takes into account the SceneResolutionPolicy and returns the value scaled to the RenderTargets coordinates
	/// </summary>
	/// <value>The scaled mouse position.</value>
	public static Vector2 ScaledMousePosition => ScaledPosition(new Vector2(_currentMouseState.X, _currentMouseState.Y));

	public static Vector2 MousePositionDelta => _currentMouseState.Position - _previousMouseState.Position;

	public static Vector2 ScaledMousePositionDelta
	{
		get
		{
			var pastPos = new Vector2(_previousMouseState.X - _resolutionOffset.X,
				_previousMouseState.Y - _resolutionOffset.Y);
			pastPos *= _resolutionScale;
			return ScaledMousePosition - pastPos;
		}
	}

	#endregion


	#region MyRegion

	public static string GetClipboardString() => _input.GetClipboardString();
	public static void SetClipboardString(string value) => _input.SetClipboardString(value);

	#endregion


}