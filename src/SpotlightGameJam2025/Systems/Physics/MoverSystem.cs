using System.Numerics;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Utilities;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;


namespace SpotlightGameJam2025;

public sealed class MoverSystem : MoonTools.ECS.System {

	private readonly Filter _moverFilter;
	private readonly Filter _moverNoStateFilter;

	public MoverSystem( World world ) : base( world ) {
		_moverFilter = FilterBuilder
					   .Include< Transform >()
					   .Include< Mover >()
					   .Include< BoxCollider >()
					   .Build();

		_moverNoStateFilter = FilterBuilder
							  .Include< Transform >()
							  .Include< Mover >()
							  .Include< BoxCollider >()
							  .Exclude< MoverState >()
							  .Build();
	}

	public override void Update( TimeSpan delta ) {
		
		foreach ( var entity in _moverNoStateFilter.Entities ) {
			Set( entity, new MoverState() );
		}
		
		var deltaTime = delta.Milliseconds / 1000f;
		foreach ( var entity in _moverFilter.Entities ) {
			ref var transform = ref Get< Transform >( entity );
			ref var mover = ref Get< Mover >( entity );
			ref var moverState = ref Get< MoverState >( entity );
			var boxColliderComponent = Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
			
			if ( mover.ShouldUseGravity ) {
				mover.Velocity += Physics.Gravity * deltaTime;
			}
			
			// moves the entity taking collisions into account by calling calculateMovement followed by applyMovement
			if ( mover.Velocity.IsZero() ) {
				continue;
			}
			
			moverState.Clear();

			var motion = mover.Velocity * deltaTime;
			CalculateMovement( boxCollider, ref motion, ref moverState, out var result );
			
			// ApplyMovement(Vector2 motion)
			{
				// 2. move entity to its new position if we have a collision else move the full amount. motion is updated when a collision occurs
				transform.Position += motion;

				// 3. do an overlap check of all Colliders that are triggers with all broadphase colliders, triggers or not.
				//    Any overlaps result in trigger events.
				// _triggerHelper?.Update();
			}

			if ( moverState.IsCollidingBelow ) {
				mover.Velocity = new Vector2( mover.Velocity.X, 0f );
			}
		}
		
	}

	private static bool CalculateMovement( Nez.BoxCollider collider, ref Vector2 motion, ref MoverState moverState, out CollisionResult collisionResult ) {
		collisionResult = new CollisionResult();
			
		// 1. move all non-trigger Colliders and get closest collision
		// skip triggers for now. we will revisit them after we move.
		if (collider.IsTrigger)
			return false;

		// fetch anything that we might collide with at our new position
		var bounds = collider.Bounds;
		bounds.X += motion.X;
		bounds.Y += motion.Y;
		var neighbors = Physics.BoxcastBroadphaseExcludingSelf(collider, ref bounds, collider.CollidesWithLayers);

		foreach (var neighbor in neighbors)
		{
			// skip triggers for now. we will revisit them after we move.
			if ( neighbor.IsTrigger ) {
				continue;
			}

			if (collider.CollidesWith(neighbor, motion, out CollisionResult _InternalcollisionResult))
			{
				// hit back off our motion
				motion -= _InternalcollisionResult.MinimumTranslationVector;

				// If we hit multiple objects, only take on the first for simplicity sake.
				if ( _InternalcollisionResult.Collider != null ) {
					collisionResult = _InternalcollisionResult;
				}
				
				// Determine collision direction based on MTV
				Vector2 normal = Vector2.Normalize(collisionResult.MinimumTranslationVector);

				// Check collision direction based on normal vector
				// A normal pointing right means collision on the left side
				if (normal.X > 0.7f)
					moverState.CollidingLeft = neighbor.Entity;
				// A normal pointing left means collision on the right side
				else if (normal.X < -0.7f)
					moverState.CollidingRight = neighbor.Entity;
				// A normal pointing up means collision below
				else if (normal.Y > 0.7f)
					moverState.CollidingBelow = neighbor.Entity;
				// A normal pointing down means collision above
				else if (normal.Y < -0.7f)
					moverState.CollidingAbove = neighbor.Entity;
				// For diagonal collisions, we can consider both directions
				else
				{
					// Diagonal collision - set both relevant directions
					if (normal.X > 0.3f)
						moverState.CollidingLeft = neighbor.Entity;
					else if (normal.X < -0.3f)
						moverState.CollidingRight = neighbor.Entity;

					if (normal.Y > 0.3f)
						moverState.CollidingBelow = neighbor.Entity;
					else if (normal.Y < -0.3f)
						moverState.CollidingAbove = neighbor.Entity;
				}
			}
		}
	
		return collisionResult.Collider != null;
	}

	private static void ApplyMovement( Vector2 motion, ref Transform transform ) {
		// 2. move entity to its new position if we have a collision else move the full amount. motion is updated when a collision occurs
		transform.Position += motion;
	}

	/// <summary>
	/// moves the entity taking collisions into account by calling calculateMovement followed by applyMovement
	/// </summary>
	/// <returns><c>true</c>, if move actor was newed, <c>false</c> otherwise.</returns>
	/// <param name="motion">Motion.</param>
	/// <param name="collisionResult">Collision result.</param>
	public static bool Move( Vector2 motion, ref Transform transform, Nez.BoxCollider collider,
							 ref MoverState moverState, out CollisionResult collisionResult ) {
		CalculateMovement( collider, ref motion, ref moverState, out collisionResult );

		ApplyMovement( motion, ref transform );

		return collisionResult.Collider != null;
	}

}
