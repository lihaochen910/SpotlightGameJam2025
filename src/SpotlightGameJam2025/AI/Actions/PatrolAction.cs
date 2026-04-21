using System.Numerics;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025.AI;

/// <summary>
/// Action: Patrol (walk back and forth)
/// </summary>
public class PatrolAction : IAction<AIContext> {
	
	private float _patrolTimer = 0f;
	private int _patrolDirection = 1;
    
	public void Execute(AIContext context) {
		ref var movement = ref context.World.Get<ActorMovement>(context.Self);
        
		// Change direction periodically or at platform edge
		if (context.DistanceToPlatformEdge < 20f) {
			_patrolDirection *= -1;
		}
        
		movement.Input = new Vector2(_patrolDirection, 0f);
        
		context.World.Set(context.Self, new AIDecision(EAIAction.Patrol));
	}
}