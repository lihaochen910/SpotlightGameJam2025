using System.Numerics;
using MoonTools.ECS;


namespace SpotlightGameJam2025.Components;

public record struct Mover( bool ShouldUseGravity = true, Vector2 Velocity = default ) {

	/// <summary>
	/// add an instant force impulse to the rigidbody using its mass. force is an acceleration in pixels per second per second. The
	/// force is multiplied by 100000 to make the values more reasonable to use.
	/// </summary>
	/// <param name="force">Force.</param>
	public void AddImpulse( Vector2 force, float deltaTime ) {
		Velocity += force * 100000 * ( 1 * deltaTime * deltaTime );
	}

}

public record struct MoverState(
	Entity? CollidingLeft,
	Entity? CollidingRight,
	Entity? CollidingAbove,
	Entity? CollidingBelow ) {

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
