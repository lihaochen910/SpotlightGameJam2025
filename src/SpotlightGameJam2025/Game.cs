using System.Numerics;
using System.Reflection;
using System.Text;
using Foster.Framework;
using Foster.Framework.MicroThreading;
using Nez;
using Nez.Timers;
using Nez.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025;

public class Game : App {
	
	public const int RenderTargetWidth = 1280;
	public const int RenderTargetHeight = 720;
	
	public const int Width = 240;
	public const int Height = 135;
	public const int Columns = Width / TileSize;
	public const int Rows = Height / TileSize + 1;
	public const int TileSize = 16;

	// Physics Layer
	public const int PL_Actor = 0;
	public const int PL_Damage = 1;
	public const int PL_FlyProp = 2;
	public const int PL_ActorSensor = 5;
	public const int PL_Trigger = 10;
	public const int PL_Platform = 20;
	public const int PL_MovePlatform = 21;

	// Gameplay Tag
	public const string TAG_Sprite = "Sprite";
	
	/// <summary>
	/// Gets the service container.
	/// </summary>
	/// <value>The service container.</value>
	public ServiceRegistry Services { get; }
	
	/// <summary>
	/// Gets the game components registered by this game.
	/// </summary>
	/// <value>The game components.</value>
	public GameSystemCollection GameSystems { get; private set; }
	
	public Scheduler Scheduler { get; private set; }
	
	/// <summary>
	/// Gets or sets the target elapsed time, this is the duration of each tick/update
	/// when <see cref="IsFixedTimeStep"/> is enabled.
	/// </summary>
	/// <value>The target elapsed time.</value>
	public TimeSpan TargetElapsedTime { get; set; }
	
	/// <summary>
	/// The total and delta time to be used for logic running in the update loop.
	/// </summary>
	public GameTime UpdateTime { get; }

	/// <summary>
	/// The total and delta time to be used for logic running in the draw loop.
	/// </summary>
	public GameTime DrawTime { get; }

	public ulong Frame { get; protected set; }

	public double TimeScale { get; set; }

	public bool IsPaused { get; protected set; }

	public Controls Controls => _controls;

	private static Game _instance;
	
	public readonly Target Screen;
	public readonly Batcher Batcher;
	
	private readonly Controls _controls;
	private readonly GraphicsDeviceManager _graphicsDeviceManager;
	private readonly MicroThreadGameSystem _microThreadGameSystem;
	private readonly TimerManager _timerManager;
	private readonly ImGuiGameSystem _imGuiGameSystem;
	private readonly UIStageGameSystem _uiStageGameSystem;
	// private readonly MoonECSSystem _moonECSSystem;
	private bool _enableImGui;

	private DebugNezUIPanel _debugNezUiPanel;


	#region GameState
	
	public enum EGameState {
		Logo,
		Title,
		Gameplay
	}
	
	public GameState CurrentState { get; private set; }
	public LogoState LogoState { get; private set; }
	public TitleState TitleState { get; private set; }
	public GameplayState GameplayState { get; private set; }
	
	#endregion

	public Game() : base(new AppConfig
	{
		ApplicationName = "0x676",
		WindowTitle = "0x676",
		Width = 2560,
		Height = 1440,
		Resizable = true,
		PreferredGraphicsDriver = OperatingSystem.IsWindows() ? GraphicsDriver.D3D12 : GraphicsDriver.Metal
	}) {
		_instance = this;

		TimeScale = 1f;
		TargetElapsedTime = TimeSpan.FromTicks(TimeSpan.TicksPerSecond / 60);
		
		UpdateTime = new GameTime();
		DrawTime = new GameTime();
		
		Services = new ServiceRegistry();
		GameSystems = new GameSystemCollection( Services );
		Services.AddService< App >( this );
		Services.AddService< Game >( this );

		SpotlightGameJam2025.Input.Initialize( Input );
		_controls = new Controls( Input );
		
		_graphicsDeviceManager = new GraphicsDeviceManager( GraphicsDevice );
		Services.AddService< IGraphicsDeviceService >( _graphicsDeviceManager );

		Screen = new Target( GraphicsDevice, RenderTargetWidth, RenderTargetHeight );
		Batcher = new ( GraphicsDevice, name: "GameBatcher" );

		SpotlightGameJam2025.Screen.Initialize( this );

		_microThreadGameSystem = new MicroThreadGameSystem( Services );
		Scheduler = _microThreadGameSystem.Scheduler;
		GameSystems.Add( _microThreadGameSystem );
		
		_timerManager = new TimerManager( Services );
		GameSystems.Add( _timerManager );
		
		_uiStageGameSystem = new UIStageGameSystem( Services );
		GameSystems.Add( _uiStageGameSystem );
		Services.AddService( _uiStageGameSystem );
		
		_imGuiGameSystem = new ImGuiGameSystem( Services );
		// GameSystems.Add( imguiGameSystem );
		Services.AddService( _imGuiGameSystem );
		
		// _moonECSSystem = new MoonECSSystem( Services );
		// GameSystems.Add( _moonECSSystem );
		// Services.AddService( _moonECSSystem );
		
		Window.OnResize += OnWindowResize;
		OnWindowResize();

#if DEBUG && !RELEASE
		Physics.Debug = true;
		_enableImGui = true;
#endif
	}

	protected override void Startup()
	{
		Log.Info($"Window: {Window.Width} x {Window.Height} ({Window.WidthInPixels}x{Window.HeightInPixels})");
		Log.Info($"Rendering Resolution: {Screen.Width} x {Screen.Height}");
		
		Assets.Load( GraphicsDevice );
		
		Physics.Gravity = new Vector2( 0, 325f );
		Physics.SpatialHashCellSize = 128;
		Physics.Reset();

		Stage.Debug = true;

		_imGuiGameSystem.GetType()
						.GetMethod( "InitGraphicsDeviceService", BindingFlags.NonPublic | BindingFlags.Instance )
						.Invoke( _imGuiGameSystem, [] );
		
		_imGuiGameSystem.GetType()
			.GetMethod( "LoadContent", BindingFlags.NonPublic | BindingFlags.Instance )
			.Invoke( _imGuiGameSystem, [] );
		
		GameSystems.Initialize();
		GameSystems.LoadContent();
		
		_debugNezUiPanel = new DebugNezUIPanel( Services );
		
		LogoState = new LogoState( Services );
		TitleState = new TitleState( Services );
		GameplayState = new GameplayState( Services );
		
#if RELEASE
		Window.Fullscreen = true;
		SetGameState( LogoState );
#else
		Window.Fullscreen = false;
		SetGameState( GameplayState );
#endif
		
		GC.Collect();

		// _microThreadGameSystem.AddTask( TestMicroThread );
	}

	protected override void Shutdown()
	{
	}

	private StringBuilder _windowTitleBuilder = new StringBuilder();
	protected override void Update() {
		var totalElapsedTime = TimeSpan.Zero;
		var elapsedTimePerUpdate = TargetElapsedTime;
		UpdateTime.Factor = IsPaused ? 0 : TimeScale;
		UpdateTime.Update(UpdateTime.Total + elapsedTimePerUpdate, elapsedTimePerUpdate, true);
		totalElapsedTime += elapsedTimePerUpdate;
		
		DrawTime.Factor = UpdateTime.Factor;
		DrawTime.Update(DrawTime.Total + totalElapsedTime, totalElapsedTime, true);

		SpotlightGameJam2025.Time.TimeScale = IsPaused ? 0 : ( float )TimeScale;
		SpotlightGameJam2025.Time.Update( elapsedTimePerUpdate.Milliseconds / 1000f );

		if ( Input.Keyboard.Pressed( Keys.F ) ) {
			Window.Fullscreen = !Window.Fullscreen;
		}
		
		if ( Input.Keyboard.Pressed( Keys.Tilde ) ) {
			_enableImGui = !_enableImGui;
			Physics.Debug = !Physics.Debug;
		}

#if !RELEASE
		if ( Input.Keyboard.Pressed( Keys.Escape ) ) {
			if ( !IsPaused ) {
				Pause();
			}
			else {
				Resume();
			}
		}
#endif

		if ( Input.Keyboard.Pressed( Keys.F1 ) ) {
			SetGameState( EGameState.Logo );
		}
		
		if ( Input.Keyboard.Pressed( Keys.F2 ) ) {
			SetGameState( EGameState.Title );
		}

		// if ( Input.Keyboard.Pressed( Keys.F5 ) ) {
		// 	_moonECSSystem.ReCreateGameWorld();
		// 	return;
		// }
		
		// // Test: Press F6 to trigger player level up
		// if ( Input.Keyboard.Pressed( Keys.F6 ) ) {
		// 	var playerFilter = _moonECSSystem.World.FilterBuilder.Include< Components.Player >().Build();
		// 	if ( playerFilter.Count > 0 ) {
		// 		var playerEntity = playerFilter.NthEntity( 0 );
		// 		_moonECSSystem.World.Set( playerEntity, new Components.ActorLevelUpPending( 1 ) );
		// 		Log.Info( "[Game] F6 pressed - triggering player level up" );
		// 	}
		// }
		
		if ( _enableImGui ) {
			_imGuiGameSystem.Update( UpdateTime );
		}

		GameSystems.Update( UpdateTime );

		CurrentState.Update( UpdateTime.Elapsed.Milliseconds / 1000f );
		
#if !RELEASE
		var totalMemory = (GC.GetTotalMemory(false) / 1048576f).ToString("F");
		_windowTitleBuilder.Clear();
		_windowTitleBuilder.AppendFormat( "{0} - {1} MB", AppConfig.WindowTitle, totalMemory );
		Window.Title = _windowTitleBuilder.ToString();
#endif
		
		Frame++;
	}

	protected override void Render() {
		Window.Clear( Color.Black );
		// Batcher.Render( Window );
		
		// Screen.Clear( 0x150e22 );
		Screen.Clear( Color.Black );
		
		CurrentState.Draw();
		
		GameSystems.Draw( DrawTime );
		
		Batcher.Render( Screen );
		Batcher.Clear();

		if ( _enableImGui ) {
			_imGuiGameSystem.Draw( DrawTime );
		}
		
		// draw screen to window
		{
			var windowSize = new Point2( Window.WidthInPixels, Window.HeightInPixels );
			var center = new Vector2( 0, 0 );
			var scale = Calc.Min( windowSize.X / ( float )Screen.Width, windowSize.Y / ( float )Screen.Height );

			Batcher.PushSampler( new( TextureFilter.Nearest, TextureWrap.Clamp, TextureWrap.Clamp ) );
			Batcher.Image(
				Screen, center + new Vector2( windowSize.X / 2f, windowSize.Y / 2f ),
				// Screen, center + new Vector2( Screen.Width / 2f, Screen.Height / 2f ),
				Screen.Bounds.Size / 2,
				Vector2.One * scale, 0, Color.White);
			Batcher.PopSampler();
			
			// Batcher.Text( Assets.PixelFont, $"Physics - Colliders: {Physics.CountColliders()}", new Vector2( 0, 0 ), Color.White );
			if ( IsPaused ) {
				Batcher.Text( Assets.PixelFont, "Paused", new Vector2( windowSize.X - 40, 0 ), Color.Red );
			}
			
			// Batcher.HollowRect( SpotlightGameJam2025.Input.MousePosition, 20f, 10f, Color.White, thickness: 1f );
			
			if ( _enableImGui ) {
				var imguiRT = _imGuiGameSystem.ImGuiRenderer.RenderTarget;
				var imguiScale = Calc.Min(windowSize.X / (float)imguiRT.Width, windowSize.Y / (float)imguiRT.Height);
				Batcher.Image(
					imguiRT,
					center + new Vector2( Window.WidthInPixels / 2f, Window.HeightInPixels / 2f ),
					imguiRT.Bounds.Size / 2,
					Vector2.One * imguiScale, 0, Color.White );
			}
			
			Batcher.Render( Window );
			Batcher.Clear();
		}
	}
	
	private void OnWindowResize() {
		// var designSize = new Point2( RenderTargetWidth, RenderTargetHeight );
		// var screenSize = new Point2( Screen.Width, Screen.Height );
		// var screenAspectRatio = (float)screenSize.X / (float)screenSize.Y;
		
		// var resolutionScaleX = (float)screenSize.X / (float)designSize.X;
		// var resolutionScaleY = (float)screenSize.Y / (float)designSize.Y;
		
		// int PixelPerfectScale = 1;
		
		// if ((float)designSize.X / (float)designSize.Y > screenAspectRatio)
		// 	PixelPerfectScale = screenSize.X / designSize.X;
		// else
		// 	PixelPerfectScale = screenSize.Y / designSize.Y;

		// if ( PixelPerfectScale == 0 ) {
		// 	PixelPerfectScale = 1;
		// }

		// RectInt finalRenderDestinationRect;
		// finalRenderDestinationRect.Width = Mathf.CeilToInt(designSize.X * resolutionScaleX);
		// finalRenderDestinationRect.Height = Mathf.CeilToInt(designSize.Y * PixelPerfectScale);
		// finalRenderDestinationRect.X = (screenSize.X - finalRenderDestinationRect.Width) / 2;
		// finalRenderDestinationRect.Y = (screenSize.Y - finalRenderDestinationRect.Height) / 2;
		
		// // _renderTarget = new Target( GraphicsDevice, Window.WidthInPixels, Window.HeightInPixels );
		// // set some values in the Input class to translate mouse position to our scaled resolution
		// // var scaleX = RenderTargetWidth / (float)Window.WidthInPixels;
		// // var scaleY = RenderTargetHeight / (float)Window.HeightInPixels;
		// var scaleX = RenderTargetWidth / (float)finalRenderDestinationRect.Width;
		// var scaleY = RenderTargetHeight / (float)finalRenderDestinationRect.Height;

		// // FIXME:
		// // SpotlightGameJam2025.Input._resolutionScale = new Vector2(scaleX, scaleY);
		// // // SpotlightGameJam2025.Input._resolutionScale = Vector2.One;
		// // SpotlightGameJam2025.Input._resolutionOffset = finalRenderDestinationRect.Position;
		
		// // Log.Info("[Game] OnWindowResized");

		// 在 Render() 方法中，计算缩放后：
		var windowSize = new Point2( Window.WidthInPixels, Window.HeightInPixels );
		var scale = Calc.Min( windowSize.X / ( float )Screen.Width, windowSize.Y / ( float )Screen.Height );

		// 计算实际渲染区域
		var scaledScreenWidth = Screen.Width * scale;
		var scaledScreenHeight = Screen.Height * scale;
		var offsetX = (windowSize.X - scaledScreenWidth) / 2f;
		var offsetY = (windowSize.Y - scaledScreenHeight) / 2f;

		// 设置 Input 的转换参数
		// 鼠标坐标转换：(mousePos - offset) / scale = Screen坐标
		SpotlightGameJam2025.Input._resolutionScale = new Vector2( 1f / scale, 1f / scale );
		SpotlightGameJam2025.Input._resolutionOffset = new Point2( ( int )offsetX, ( int )offsetY );
	}
	
	/// <summary>
	/// This will pause the game.
	/// </summary>
	public void Pause()
	{
		IsPaused = true;
		Log.Info( "[Game] pause" );
	}
	
	/// <summary>
	/// This will resume the game.
	/// </summary>
	public void Resume()
	{
		IsPaused = false;
		Log.Info( "[Game] resume" );
	}
	
	#region Systems access

	public MicroThread AddMicroThreadTask( Func< Task > microThreadFunction, long priority = 0 ) {
		return _microThreadGameSystem.AddTask( microThreadFunction, priority );
	}

	// /// <summary>
	// /// starts a coroutine. Coroutines can yeild ints/floats to delay for seconds or yeild to other calls to startCoroutine.
	// /// Yielding null will make the coroutine get ticked the next frame.
	// /// </summary>
	// /// <returns>The coroutine.</returns>
	// /// <param name="enumerator">Enumerator.</param>
	// public static ICoroutine StartCoroutine(IEnumerator enumerator)
	// {
	// 	return _instance._coroutineManager.StartCoroutine(enumerator);
	// }

	/// <summary>
	/// schedules a one-time or repeating timer that will call the passed in Action
	/// </summary>
	/// <param name="timeInSeconds">Time in seconds.</param>
	/// <param name="repeats">If set to <c>true</c> repeats.</param>
	/// <param name="context">Context.</param>
	/// <param name="onTime">On time.</param>
	public static Nez.ITimer Schedule(float timeInSeconds, bool repeats, object context, Action<Nez.ITimer> onTime)
	{
		return _instance._timerManager.Schedule(timeInSeconds, repeats, context, onTime);
	}

	/// <summary>
	/// schedules a one-time timer that will call the passed in Action after timeInSeconds
	/// </summary>
	/// <param name="timeInSeconds">Time in seconds.</param>
	/// <param name="context">Context.</param>
	/// <param name="onTime">On time.</param>
	public static Nez.ITimer Schedule(float timeInSeconds, object context, Action<Nez.ITimer> onTime)
	{
		return _instance._timerManager.Schedule(timeInSeconds, false, context, onTime);
	}

	/// <summary>
	/// schedules a one-time or repeating timer that will call the passed in Action
	/// </summary>
	/// <param name="timeInSeconds">Time in seconds.</param>
	/// <param name="repeats">If set to <c>true</c> repeats.</param>
	/// <param name="onTime">On time.</param>
	public static Nez.ITimer Schedule(float timeInSeconds, bool repeats, Action<Nez.ITimer> onTime)
	{
		return _instance._timerManager.Schedule(timeInSeconds, repeats, null, onTime);
	}

	/// <summary>
	/// schedules a one-time timer that will call the passed in Action after timeInSeconds
	/// </summary>
	/// <param name="timeInSeconds">Time in seconds.</param>
	/// <param name="onTime">On time.</param>
	public static Nez.ITimer Schedule(float timeInSeconds, Action<Nez.ITimer> onTime)
	{
		return _instance._timerManager.Schedule(timeInSeconds, false, null, onTime);
	}

	#endregion

	public void SetGameState( EGameState gameState ) {
		switch ( gameState ) {
			case EGameState.Logo:     SetGameState( LogoState ); break;
			case EGameState.Title:    SetGameState( TitleState ); break;
			case EGameState.Gameplay: SetGameState( GameplayState ); break;
		}
	}

	public void SetGameState( GameState gameState ) {
		if ( CurrentState != null ) {
			CurrentState.Exit();
		}

		gameState.Enter();
		CurrentState = gameState;
	}

	private async Task TestMicroThread() {
		Log.Info( "TestMicroThread Start!" );
		
		// Test the new WaitForSeconds functionality
		Log.Info( "Waiting for 1 second..." );
		await _microThreadGameSystem.WaitForSeconds( 1.0f );
		Log.Info( "1 second wait completed!" );
		
		Log.Info( "Waiting for 0.5 seconds..." );
		await _microThreadGameSystem.WaitForSeconds( 0.5f );
		Log.Info( "0.5 second wait completed!" );
		
		// Test frame-based waiting
		Log.Info( "Waiting for 3 frames..." );
		for ( int i = 0; i < 3; i++ ) {
			await _microThreadGameSystem.NextFrame();
			Log.Info( $"Frame {i + 1} completed" );
		}
		
		Log.Info( "TestMicroThread Finished!" );
	}
}
