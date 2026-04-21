using System.Numerics;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025.AI;

/// <summary>
/// Action: Flee from player (retreat)
/// </summary>
public class FleeFromPlayerAction : IAction<AIContext> {
	public void Execute( AIContext context ) {
		if ( context.PlayerEntity == null ) return;

		// Move away from player
		context.World.Set( context, new InputMoveAxis( new Vector2(
			context.DirectionToPlayer.X > 0 ? -1f : 1f,
			0f
		) ) );

		context.World.Set( context, new AIDecision( EAIAction.Flee ) );
	}
}
