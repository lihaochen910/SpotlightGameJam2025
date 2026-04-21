using Foster.Framework;
using Foster.Framework.MicroThreading;


namespace SpotlightGameJam2025;

public class GameState {

	public Game Game { get; }
	public UIStageGameSystem UiStage { get; }

	/// <summary>
	/// Gets the services registry.
	/// </summary>
	/// <value>The services registry.</value>
	public IServiceRegistry Services { get; }
	
	protected GameState( IServiceRegistry registry ) {
		Services = registry;
		Game = registry.GetService< Game >();
		UiStage = registry.GetService< UIStageGameSystem >();
	}

	public void SetGameState( Game.EGameState gameState ) => Game.SetGameState( gameState );

	public virtual void Enter() {}
	public virtual void Exit() {}

	public virtual void Update( float deltaTime ) {}
	public virtual void Draw() {}

	/// <summary>
	/// Allows to wait for next frame.
	/// </summary>
	/// <returns>ChannelMicroThreadAwaiter&lt;System.Int32&gt;.</returns>
	public ChannelMicroThreadAwaiter< int > MicroThreadNextFrame() {
		return Game.Scheduler.NextFrame();
	}

	/// <summary>
	/// Allows to wait for the specified number of seconds in a micro thread.
	/// </summary>
	/// <param name="seconds">The number of seconds to wait.</param>
	/// <returns>TimerMicroThreadAwaiter.</returns>
	public TimerMicroThreadAwaiter MicroThreadWaitForSeconds( float seconds ) {
		return Game.Scheduler.WaitForSeconds( seconds );
	}
	
}
