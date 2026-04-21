using Foster.Framework;
using Foster.Framework.MicroThreading;


namespace SpotlightGameJam2025;

public class MicroThreadGameSystem : GameSystemBase {

	/// <summary>
	/// Gets the scheduler.
	/// </summary>
	/// <value>The scheduler.</value>
	public Scheduler Scheduler { get; private set; }

	public MicroThreadGameSystem( IServiceRegistry registry ) : base( registry ) {
		Scheduler = new Scheduler();
		Scheduler.ActionException += Scheduler_ActionException;
	}

	public override void Update( GameTime gameTime ) {
		// Update timers with delta time
		Scheduler.UpdateTimers( ( float )gameTime.Elapsed.TotalSeconds );
		
		// Run current micro threads
		Scheduler.Run();
	}

	/// <summary>
	/// Allows to wait for next frame.
	/// </summary>
	/// <returns>ChannelMicroThreadAwaiter&lt;System.Int32&gt;.</returns>
	public ChannelMicroThreadAwaiter< int > NextFrame() {
		return Scheduler.NextFrame();
	}

	/// <summary>
	/// Allows to wait for the specified number of seconds.
	/// </summary>
	/// <param name="seconds">The number of seconds to wait.</param>
	/// <returns>TimerMicroThreadAwaiter.</returns>
	public TimerMicroThreadAwaiter WaitForSeconds( float seconds ) {
		return Scheduler.WaitForSeconds( seconds );
	}

	/// <summary>
	/// Adds the specified micro thread function.
	/// </summary>
	/// <param name="microThreadFunction">The micro thread function.</param>
	/// <returns>MicroThread.</returns>
	public MicroThread AddTask( Func< Task > microThreadFunction, long priority = 0 ) {
		var microThread = Scheduler.Create();
		microThread.Priority = priority;
		microThread.Start( microThreadFunction );
		return microThread;
	}

	/// <summary>
	/// Waits all micro thread finished their task completion.
	/// </summary>
	/// <param name="microThreads">The micro threads.</param>
	/// <returns>Task.</returns>
	public async Task WhenAll( params MicroThread[] microThreads ) {
		await Scheduler.WhenAll( microThreads );
	}

	private void Scheduler_ActionException( Scheduler scheduler, SchedulerEntry schedulerEntry, Exception e ) {
		HandleSynchronousException( schedulerEntry, e );
	}

	private void HandleSynchronousException( SchedulerEntry schedulerEntry, Exception e ) {
		Log.Error( $"Unexpected exception while executing a script.\n{e.Message}" );

		// // Only crash if live scripting debugger is not listening
		// if (Scheduler.PropagateExceptions)
		// 	ExceptionDispatchInfo.Capture(e).Throw();
		//
		// // Remove script from all lists
		// var syncScript = script as SyncScript;
		// if (syncScript != null)
		// {
		// 	syncScripts.Remove(syncScript);
		// }
		//
		// registeredScripts.Remove(script);
	}

}
