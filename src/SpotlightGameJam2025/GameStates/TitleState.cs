using Foster.Framework;
using Foster.Framework.MicroThreading;
using SpotlightGameJam2025.UI;


namespace SpotlightGameJam2025;

/// <summary>
/// Title state displaying the main menu with PanelMainMenu and handling UI interactions
/// Waits for any key input to transition to gameplay state
/// </summary>
public class TitleState : GameState {
	
	private PanelMainMenu _mainMenu;
	private MicroThread _microThread;
	private bool _isTransitioning = false;

	public TitleState( IServiceRegistry registry ) : base( registry ) {
		_mainMenu = new PanelMainMenu( Game );
	}

	public override void Enter() {
		UiStage.MenuLayer.AddElement( _mainMenu );
		_microThread = Game.AddMicroThreadTask( Coroutine );
		_isTransitioning = false;
		_mainMenu.ResetInput(); // Reset input state when entering
	}

	public override void Update( float deltaTime ) {
		_mainMenu.Tick( deltaTime );
	}

	public override void Exit() {
		_mainMenu.Remove();
		_microThread = null;
	}

	private async Task Coroutine() {
		// Fade in from black when entering title state
		UiStage.SetFadeColor( Color.Black );
		UiStage.FadeOut( 0.5f );
		await MicroThreadWaitForSeconds( 0.5f );
		
		// Wait for any key input to start the game
		while ( !_mainMenu.AnyKeyPressed && !_isTransitioning ) {
			await MicroThreadWaitForSeconds( 0.1f ); // Check every 100ms
		}
		
		// Start transition to gameplay if not already transitioning
		if ( !_isTransitioning && _mainMenu.AnyKeyPressed ) {
			_isTransitioning = true;
			await StartGameTransition();
		}
	}
	
	/// <summary>
	/// Handle the transition from title screen to gameplay
	/// </summary>
	private async Task StartGameTransition() {
		Log.Info( "Starting game transition from title screen" );
		
		// Fade to black before transitioning
		UiStage.FadeIn( 0.5f, Color.Black );
		await MicroThreadWaitForSeconds( 0.5f );
		
		// Transition to gameplay state
		// Note: Uncomment when gameplay state is ready
		SetGameState( Game.EGameState.Gameplay );
		
		// For now, just log that we would transition
		Log.Info( "Would transition to gameplay state here" );
		
		// Reset for testing - fade back out
		UiStage.FadeOut( 0.5f );
		await MicroThreadWaitForSeconds( 0.5f );
		_isTransitioning = false;
		_mainMenu.ResetInput();
	}

}
