using System.Numerics;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025.AI;

/// <summary>
/// Action: Idle behavior (stand still)
/// </summary>
public class IdleAction : IAction<AIContext> {
	public void Execute(AIContext context) {
		if (!context.World.Has<ActorMovement>(context.Self)) return;
        
		ref var movement = ref context.World.Get<ActorMovement>(context.Self);
		movement.Input = Vector2.Zero;
        
		context.World.Set(context.Self, new AIDecision(EAIAction.Idle));
	}
}