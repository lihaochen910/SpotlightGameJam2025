using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Messages;


namespace SpotlightGameJam2025;

public sealed class GameOverDetectSystem : MoonTools.ECS.System {

	private readonly Game _game;

	public GameOverDetectSystem( World world, Game game ) : base( world ) {
		_game = game;
	}

	public override void Update( TimeSpan delta ) {
		// Check if player died
		if ( SomeMessage< PlayerDead >() ) {
			Log.Info( $"[GameOverDetectSystem] PlayerDead detected." );
			
			// Send GameOver message
			Send( new Messages.GameOver( Messages.EGameOverReason.PlayerDead ) );
			
			// Pause the game to stop gameplay
			_game?.Pause();
		}
	}

}
