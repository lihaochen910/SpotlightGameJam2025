using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025.AI;

/// <summary>
/// Evaluates health percentage (1.0 = full health, 0.0 = dead)
/// </summary>
public class HealthAppraisal : IAppraisal< AIContext > {
	public float GetScore( AIContext context ) {
		var maxHealth = 0f;
		var health = 0f;

		// Health information
		if ( context.World.Has< ActorHealth >( context ) ) {
			ref var actorHealth = ref context.World.Get< ActorHealth >( context );
			health = actorHealth.Value;
			maxHealth = actorHealth.MaxValue;
		}
		
		if ( maxHealth <= 0 ) return 0f;
		return health / maxHealth;
	}
}


/// <summary>
/// Evaluates inverse health (1.0 = dead, 0.0 = full health)
/// Useful for defensive behaviors
/// </summary>
public class LowHealthAppraisal : IAppraisal<AIContext> {
	public float GetScore(AIContext context) {
		var maxHealth = 0f;
		var health = 0f;

		// Health information
		if ( context.World.Has< ActorHealth >( context ) ) {
			ref var actorHealth = ref context.World.Get< ActorHealth >( context );
			health = actorHealth.Value;
			maxHealth = actorHealth.MaxValue;
		}
		
		if (maxHealth <= 0) return 1f;
		return 1f - (health / maxHealth);
	}
}
