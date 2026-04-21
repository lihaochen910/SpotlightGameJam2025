using System.Numerics;
using MoonTools.ECS;


namespace SpotlightGameJam2025.Components;

public record struct ArcadeRigidbody(
	float Mass,
	float Elasticity = 0f,
	float Friction = 0f,
	float Glue = 0f,
	bool ShouldUseGravity = true,
	float GravityScale = 1f,
	Vector2 Velocity = default,
	float InverseMass = 0f ) {
	
	/// <summary>
	/// rigidbodies with a mass of 0 are considered immovable. Changing velocity and collisions will have no effect on them.
	/// </summary>
	/// <value><c>true</c> if is immovable; otherwise, <c>false</c>.</value>
	public bool IsImmovable => Mass < 0.0001f;
	
	/// <summary>
	/// add an instant force impulse to the rigidbody using its mass. force is an acceleration in pixels per second per second. The
	/// force is multiplied by 100000 to make the values more reasonable to use.
	/// </summary>
	/// <param name="force">Force.</param>
	public void AddImpulse(Vector2 force, float deltaTime)
	{
		if (!IsImmovable)
			Velocity += force * 100000 * (InverseMass * deltaTime * deltaTime);
	}
	
}


public record struct ArcadeRigidbodyState(
	Entity? CollidingLeft,
	Entity? CollidingRight,
	Entity? CollidingAbove,
	Entity? CollidingBelow,
	Vector2 Motion = default ) {

	/// is the character colliding right ?
	public bool IsCollidingRight => CollidingRight != null;

	/// is the character colliding left ?
	public bool IsCollidingLeft => CollidingLeft != null;

	/// is the character colliding with something above it ?
	public bool IsCollidingAbove => CollidingAbove != null;
	
	/// is the character colliding with something above it ?
	public bool IsCollidingBelow => CollidingBelow != null;
	
	/// is the character colliding with anything ?
	public bool HasCollisions => IsCollidingRight || IsCollidingLeft || IsCollidingAbove || IsCollidingBelow;

	public void Clear() {
		CollidingLeft = null;
		CollidingRight = null;
		CollidingAbove = null;
		CollidingBelow = null;
	}
	
}
