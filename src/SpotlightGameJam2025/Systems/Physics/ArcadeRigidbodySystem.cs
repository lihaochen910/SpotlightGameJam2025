using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public sealed class ArcadeRigidbodySystem : MoonTools.ECS.System {

	private readonly Filter _arcadeRigidbodyFilter;
	private readonly Filter _arcadeRigidbodyNoStateFilter;

	public ArcadeRigidbodySystem( World world ) : base( world ) {
		_arcadeRigidbodyFilter = FilterBuilder
								 .Include< Transform >()
								 .Include< ArcadeRigidbody >()
								 .Include< BoxCollider >()
								 .Build();
		
		_arcadeRigidbodyNoStateFilter = FilterBuilder
										.Include< Transform >()
										.Include< ArcadeRigidbody >()
										.Include< BoxCollider >()
										.Exclude< ArcadeRigidbodyState >()
										.Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _arcadeRigidbodyNoStateFilter.Entities ) {
			Set( entity, new ArcadeRigidbodyState() );
		}
		
		var deltaTime = delta.Milliseconds / 1000f;
		foreach ( var entity in _arcadeRigidbodyFilter.Entities ) {
			ref var transform = ref Get< Transform >( entity );
			ref var arcadeRigidbody = ref Get< ArcadeRigidbody >( entity );
			ref var arcadeRigidbodyState = ref Get< ArcadeRigidbodyState >( entity );
			var boxColliderComponent = Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;

			if ( arcadeRigidbody.IsImmovable || boxCollider == null ) {
				arcadeRigidbody.Velocity = Vector2.Zero;
				continue;
			}
			
			arcadeRigidbody.InverseMass = 1 / arcadeRigidbody.Mass;

			if ( arcadeRigidbody.ShouldUseGravity ) {
				arcadeRigidbody.Velocity += Physics.Gravity * arcadeRigidbody.GravityScale * deltaTime;
			}
			
			Vector2 externalVelocity = Vector2.Zero;
			// if ( arcadeRigidbodyState.IsCollidingBelow &&
			// 	 Has< ArcadeRigidbody >( arcadeRigidbodyState.CollidingBelow!.Value ) ) {
			// 	ref var belowArcadeRigidbody = ref Get< ArcadeRigidbody >( arcadeRigidbodyState.CollidingBelow!.Value );
			// 	externalVelocity += belowArcadeRigidbody.Velocity;
			// }

			var motion = ( arcadeRigidbody.Velocity + externalVelocity ) * deltaTime;
			transform.Position += motion;
			
			arcadeRigidbodyState.Clear();
			arcadeRigidbodyState.Motion = motion;
			
			CollisionResult collisionResult;

			// fetch anything that we might collide with at our new position
			var neighbors = Physics.BoxcastBroadphaseExcludingSelf(boxCollider, boxCollider.CollidesWithLayers);
			foreach (var neighbor in neighbors) {
				// if the neighbor collider is of the same entity, ignore it
				if ( neighbor.Entity == entity ||
					 neighbor.Entity is null ) {
					continue;
				}

				if ( neighbor.IsTrigger ) {
					continue;
				}

				if (boxCollider.CollidesWith(neighbor, out collisionResult))
				{
					// Determine collision direction based on MTV first
					var normalMTV = Vector2.Normalize(collisionResult.MinimumTranslationVector);
					bool isCollidingFromAbove = normalMTV.Y > 0.7f; // Player is on top of the neighbor

					// Check if neighbor is a moving platform
    				bool neighborIsPlatform = Has<Platform>(neighbor.Entity!.Value);

					// if the neighbor has an ArcadeRigidbody we handle full collision response. If not, we calculate things based on the
					// neighbor being immovable.
					if ( Has< ArcadeRigidbody >( neighbor.Entity!.Value ) ) {
						ref var neighborRigidbody = ref Get< ArcadeRigidbody >( neighbor.Entity!.Value );
						ref var neighborTransform = ref Get< Transform >( neighbor.Entity!.Value );

						//  // Special handling for standing on a moving platform
						// if (neighborIsPlatform && isCollidingFromAbove && neighborRigidbody.Velocity.Y < 0) {
						// 	// Platform is moving up and player is on top
						// 	// Simply move the player with the platform without collision response
						// 	// ProcessOverlap(ref arcadeRigidbody, ref transform, ref neighborRigidbody, 
						// 	// 			ref neighborTransform, ref collisionResult.MinimumTranslationVector);
						// 	
						// 	// Inherit platform's vertical velocity if moving up
						// 	if (arcadeRigidbody.Velocity.Y >= 0) {
						// 		arcadeRigidbody.Velocity = new Vector2(
						// 			arcadeRigidbody.Velocity.X,
						// 			neighborRigidbody.Velocity.Y
						// 		);
						// 		
						// 		transform.Position += neighborRigidbody.Velocity * deltaTime;
						// 	}
						// }
						// else {
							// Normal collision response for other cases
							ProcessOverlap(ref arcadeRigidbody, ref transform, ref neighborRigidbody, 
										ref neighborTransform, ref collisionResult.MinimumTranslationVector);
							ProcessCollision(ref arcadeRigidbody, ref neighborRigidbody, 
										ref collisionResult.MinimumTranslationVector);
						// }

						// ProcessOverlap( ref arcadeRigidbody, ref transform, ref neighborRigidbody, ref neighborTransform, ref collisionResult.MinimumTranslationVector);
						// ProcessCollision(ref arcadeRigidbody, ref neighborRigidbody, ref collisionResult.MinimumTranslationVector);
					}
					// else if ( Has< Mover >( neighbor.Entity!.Value ) ) {
					// 	ref var neighborTransform = ref Get< Transform >( neighbor.Entity.Value );
					// 	ref var neighborMoverState = ref Get< MoverState >( neighbor.Entity.Value );
					// 	var neighborBoxColliderComponent = Get< BoxCollider >( neighbor.Entity.Value );
					// 	var neighborBoxCollider = RefValueStorage< Nez.Collider >.GetValue( neighborBoxColliderComponent.Id ) as Nez.BoxCollider;
					// 	
					// 	MoverSystem.Move( collisionResult.MinimumTranslationVector, ref neighborTransform, neighborBoxCollider,
					// 		ref neighborMoverState, out var moverCollisionResult );
					// 	
					// 	Log.Info( $"push Mover: {collisionResult.MinimumTranslationVector}" );
					// }
					else {
						// neighbor has no ArcadeRigidbody so we assume its immovable and only move ourself
						transform.Position -= collisionResult.MinimumTranslationVector;
						var relativeVelocity = arcadeRigidbody.Velocity;
						CalculateResponseVelocity(ref arcadeRigidbody, ref relativeVelocity,
							ref collisionResult.MinimumTranslationVector,
							out relativeVelocity);
						arcadeRigidbody.Velocity += relativeVelocity;
					}
					
					// Determine collision direction based on MTV
					Vector2 normal = Vector2.Normalize(collisionResult.MinimumTranslationVector);

					// Check collision direction based on normal vector
					// A normal pointing right means collision on the left side
					if (normal.X > 0.7f)
						arcadeRigidbodyState.CollidingLeft = neighbor.Entity;
					// A normal pointing left means collision on the right side
					else if (normal.X < -0.7f)
						arcadeRigidbodyState.CollidingRight = neighbor.Entity;
					// A normal pointing up means collision below
					else if (normal.Y > 0.7f)
						arcadeRigidbodyState.CollidingBelow = neighbor.Entity;
					// A normal pointing down means collision above
					else if (normal.Y < -0.7f)
						arcadeRigidbodyState.CollidingAbove = neighbor.Entity;
					// For diagonal collisions, we can consider both directions
					else
					{
						// Diagonal collision - set both relevant directions
						if (normal.X > 0.3f)
							arcadeRigidbodyState.CollidingLeft = neighbor.Entity;
						else if (normal.X < -0.3f)
							arcadeRigidbodyState.CollidingRight = neighbor.Entity;
        
						if (normal.Y > 0.3f)
							arcadeRigidbodyState.CollidingBelow = neighbor.Entity;
						else if (normal.Y < -0.3f)
							arcadeRigidbodyState.CollidingAbove = neighbor.Entity;
					}
				}
			}
		}
	}
	
	/// <summary>
	/// separates two overlapping rigidbodies. Handles the case of either being immovable as well.
	/// </summary>
	/// <param name="other">Other.</param>
	/// <param name="minimumTranslationVector"></param>
	void ProcessOverlap(ref ArcadeRigidbody self, ref Transform selfTransform, ref ArcadeRigidbody other, ref Transform otherTransform, ref Vector2 minimumTranslationVector)
	{
		if (self.IsImmovable)
		{
			otherTransform.Position += minimumTranslationVector;
		}
		else if (other.IsImmovable)
		{
			selfTransform.Position -= minimumTranslationVector;
		}
		else
		{
			selfTransform.Position -= minimumTranslationVector * 0.5f;
			otherTransform.Position += minimumTranslationVector * 0.5f;
		}
	}

	/// <summary>
	/// handles the collision of two non-overlapping rigidbodies. New velocities will be assigned to each rigidbody as appropriate.
	/// </summary>
	/// <param name="other">Other.</param>
	void ProcessCollision(ref ArcadeRigidbody self, ref ArcadeRigidbody other, ref Vector2 minimumTranslationVector)
	{
		// we compute a response for the two colliding objects. The calculations are based on the relative velocity of the objects
		// which gets reflected along the collided surface normal. Then a part of the response gets added to each object based on mass.
		var relativeVelocity = self.Velocity - other.Velocity;

		CalculateResponseVelocity( ref self, ref relativeVelocity, ref minimumTranslationVector, out relativeVelocity);

		// now we use the masses to linearly scale the response on both rigidbodies
		var totalInverseMass = self.InverseMass + other.InverseMass;
		var ourResponseFraction = self.InverseMass / totalInverseMass;
		var otherResponseFraction = other.InverseMass / totalInverseMass;

		self.Velocity += relativeVelocity * ourResponseFraction;
		other.Velocity -= relativeVelocity * otherResponseFraction;
	}

	/// <summary>
	/// given the relative velocity between the two objects and the MTV this method modifies the relativeVelocity to make it a collision
	/// response.
	/// </summary>
	/// <param name="relativeVelocity">Relative velocity.</param>
	/// <param name="minimumTranslationVector">Minimum translation vector.</param>
	void CalculateResponseVelocity(ref ArcadeRigidbody self, ref Vector2 relativeVelocity, ref Vector2 minimumTranslationVector,
								   out Vector2 responseVelocity)
	{
		// first, we get the normalized MTV in the opposite direction: the surface normal
		var inverseMTV = minimumTranslationVector * -1f;
		Vector2 normal = Vector2.Normalize(inverseMTV);

		// the velocity is decomposed along the normal of the collision and the plane of collision.
		// The elasticity will affect the response along the normal (normalVelocityComponent) and the friction will affect
		// the tangential component of the velocity (tangentialVelocityComponent)
		float n = Vector2.Dot(relativeVelocity, normal);

		var normalVelocityComponent = normal * n;
		var tangentialVelocityComponent = relativeVelocity - normalVelocityComponent;

		if (n > 0.0f)
			normalVelocityComponent = Vector2.Zero;

		// if the squared magnitude of the tangential component is less than glue then we bump up the friction to the max
		var coefficientOfFriction = self.Friction;
		if (tangentialVelocityComponent.LengthSquared() < self.Glue)
			coefficientOfFriction = 1.01f;

		// elasticity affects the normal component of the velocity and friction affects the tangential component
		responseVelocity = -(1.0f + self.Elasticity) * normalVelocityComponent -
		                   coefficientOfFriction * tangentialVelocityComponent;
	}
	
}
