using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025.AI;

/// <summary>
/// Evaluates distance to player (0.0 = very far, 1.0 = very close)
/// </summary>
public class PlayerProximityAppraisal : IAppraisal<AIContext> {
	private readonly float _maxDistance;
    
	public PlayerProximityAppraisal(float maxDistance = 200f) {
		_maxDistance = maxDistance;
	}
    
	public float GetScore(AIContext context) {
		if (context.PlayerEntity == null) return 0f;
        
		// Inverse distance: closer = higher score
		float normalizedDistance = Math.Clamp(context.DistanceToPlayer / _maxDistance, 0f, 1f);
		return 1f - normalizedDistance;
	}
}

/// <summary>
/// Evaluates if player is visible
/// </summary>
public class PlayerVisibilityAppraisal : IAppraisal<AIContext> {
	public float GetScore(AIContext context) {
		return context.CanSeePlayer ? 1f : 0f;
	}
}