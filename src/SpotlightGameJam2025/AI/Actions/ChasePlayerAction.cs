using System.Numerics;
using Foster.Framework;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025.AI;

/// <summary>
/// Action: Chase the player
/// </summary>
public class ChasePlayerAction : IAction<AIContext> {
	
	public void EndExecute( AIContext context ) {
		context.World.Remove< InputMoveAxis >( context );
	}

	public void Execute(AIContext context) {
		if ( context.PlayerEntity == null ) return;
		
		// Set movement input towards player
		context.World.Set( context, new InputMoveAxis( new Vector2(
			context.DirectionToPlayer.X > 0 ? 1f : -1f,
			0f
		) ) );
        
		// Mark selected action for debugging/state management
		context.World.Set( context, new AIDecision( EAIAction.Chase ) );
	}
}