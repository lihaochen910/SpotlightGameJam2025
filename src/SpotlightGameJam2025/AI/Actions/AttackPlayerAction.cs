using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;


namespace SpotlightGameJam2025.AI;

/// <summary>
/// Action: Attack the player
/// </summary>
public class AttackPlayerAction : IAction<AIContext> {
	public void Execute( AIContext context ) {
		if ( context.PlayerEntity == null ) return;

		// // Enable damage caster (similar to player attack system)
		// var relations = context.World.OutRelations<TransformParentChildRelation>(context.Self);
		// foreach (var child in relations) {
		// 	if (context.World.Has<DamageCaster>(child)) {
		// 		ref var damageCaster = ref context.World.Get<DamageCaster>(child);
		// 		damageCaster.Enabled = true;
		//               
		// 		// Update damage direction
		// 		damageCaster.DamageInfo.KnockbackDirection = context.DirectionToPlayer;
		// 	}
		// }

		context.World.Set( context, new InputAttackHit() );
		context.World.Set( context, new AIDecision( EAIAction.Attack ) );
	}
}