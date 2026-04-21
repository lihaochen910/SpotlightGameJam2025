using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025.AI;

/// <summary>
/// Evaluates if near platform edge (for safety)
/// </summary>
public class PlatformEdgeAppraisal : IAppraisal<AIContext> {
	private readonly float _dangerDistance;
    
	public PlatformEdgeAppraisal(float dangerDistance = 30f) {
		_dangerDistance = dangerDistance;
	}
    
	public float GetScore(AIContext context) {
		if (!context.IsGrounded || context.Platform == null) return 0f;
        
		// Higher score when closer to edge
		return Math.Clamp(1f - (context.DistanceToPlatformEdge / _dangerDistance), 0f, 1f);
	}
}

/// <summary>
/// Checks if on ground
/// </summary>
public class IsGroundedAppraisal : IAppraisal<AIContext> {
	public float GetScore(AIContext context) {
		return context.IsGrounded ? 1f : 0f;
	}
}