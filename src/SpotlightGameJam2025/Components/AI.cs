using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.AI;


namespace SpotlightGameJam2025.Components;

/// <summary>
/// Context data for AI decision making
/// </summary>
public struct AIContext {
	
	public Entity Self;
	public World World;
    
	// Cached query results to avoid repeated lookups
	public Entity? PlayerEntity;
	public float DistanceToPlayer;
	public Vector2 DirectionToPlayer;
    
	// State information
	public float Health;
	public float MaxHealth;
	public bool IsGrounded;
	public bool CanSeePlayer;
    
	// Platform information
	public Entity? Platform;
	public float DistanceToPlatformEdge;
    
	public AIContext(Entity self, World world) {
		Self = self;
		World = world;
		PlayerEntity = null;
		DistanceToPlayer = float.MaxValue;
		DirectionToPlayer = Vector2.Zero;
		Health = 0f;
		MaxHealth = 0f;
		IsGrounded = false;
		CanSeePlayer = false;
		Platform = null;
		DistanceToPlatformEdge = 0f;
	}

	public static implicit operator Entity( in AIContext context ) => context.Self;
	public static implicit operator World( in AIContext context ) => context.World;

}

/// <summary>
/// Stores the UtilityAI instance for an entity
/// </summary>
public record struct UtilityAIController {
	
	[RefValue(typeof(UtilityAI<AIContext>))]
	public int Id { get; set; }
    
	public float UpdatePeriod;
	public float ElapsedTime;
    
	public UtilityAIController(int id, float updatePeriod = 0.2f) {
		Id = id;
		UpdatePeriod = updatePeriod;
		ElapsedTime = updatePeriod;
	}
	
}


public enum EAIAction {
	Idle,
	Patrol,
	Chase,
	Flee,
	Attack
}

/// <summary>
/// Marks which AI action was selected this frame
/// </summary>
public record struct AIDecision(EAIAction Action);

/// <summary>
/// Tracks the currently executing action for an AI entity
/// Used to detect action changes and call BeginExecute/EndExecute
/// </summary>
public record struct AIActionRef(int ActionId);
