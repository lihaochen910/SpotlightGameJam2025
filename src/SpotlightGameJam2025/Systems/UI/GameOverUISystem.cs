using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Messages;
using SpotlightGameJam2025.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025;

/// <summary>
/// System responsible for managing the Game Over UI display
/// Listens for GameOver messages and shows the GameOver widget
/// </summary>
public sealed class GameOverUISystem : MoonTools.ECS.System {

	private readonly Filter _platformFilter;
	private readonly UIStageGameSystem _uiStageGameSystem;
	private Game _game;
	private WidgetGameOver? _gameOverWidget;
	private bool _gameOverShown = false;

	public GameOverUISystem( World world, IServiceRegistry services ) : base( world ) {
		_platformFilter = FilterBuilder
						  .Include< PlatformHeight >()
						  .Build();

		_game = services.GetService< Game >();
		_uiStageGameSystem = services.GetService< UIStageGameSystem >();
	}

	public override void Update( TimeSpan delta ) {
		// Check if GameOver message was sent and we haven't shown the UI yet
		if ( SomeMessage< GameOver >() && !_gameOverShown ) {
			ShowGameOverUI();
			_gameOverShown = true;
		}
	}
	
	private void ShowGameOverUI() {
		// Get the maximum height from platform
		float maxHeight = GetMaxPlatformHeight();
		
		// Create and configure the GameOver widget
		_gameOverWidget = new WidgetGameOver();
		_gameOverWidget.UpdateStats( maxHeight );
		
		// Handle button events
		_gameOverWidget.OnRestartClicked += OnRestartGame;
		_gameOverWidget.OnMainMenuClicked += OnReturnToMainMenu;
		
		// Add to overlay layer
		_uiStageGameSystem.OverlayLayer.AddElement( _gameOverWidget );
	}

	private void DetachButtonCallback() {
		_gameOverWidget.OnRestartClicked -= OnRestartGame;
		_gameOverWidget.OnMainMenuClicked -= OnReturnToMainMenu;
	}
	
	private float GetMaxPlatformHeight() {
		// Find platform entity and get its height
		if ( _platformFilter.Count > 0 ) {
			var platformEntity = _platformFilter.NthEntity( 0 );
			if ( Has< PlatformHeight >( platformEntity ) ) {
				ref var platformHeight = ref Get< PlatformHeight >( platformEntity );
				return platformHeight.Value;
			}
		}
		return 0f;
	}
	
	private void OnRestartGame() {
		DetachButtonCallback();
		
		// Get the game service and restart gameplay
		var game = _game;
		if ( game != null ) {
			// Resume the game first
			game.Resume();
			
			// Switch to gameplay state (this will recreate the world)
			game.SetGameState( Game.EGameState.Gameplay );
		}
	}
	
	private void OnReturnToMainMenu() {
		DetachButtonCallback();
		
		// Get the game service and return to title
		var game = _game;
		if ( game != null ) {
			// Resume the game first
			game.Resume();
			
			// Switch to title state
			game.SetGameState( Game.EGameState.Title );
		}
	}
}
