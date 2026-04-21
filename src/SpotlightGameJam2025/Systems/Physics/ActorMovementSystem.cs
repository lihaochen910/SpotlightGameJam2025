using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public class ActorMovementSystem : MoonTools.ECS.System {

	private readonly Filter _filter;
	private readonly Filter _noStateFilter;

	public ActorMovementSystem( World world ) : base( world ) {
		_noStateFilter = FilterBuilder
						.Include< ArcadeRigidbody >()
						.Include< ActorMovement >()
						.Exclude< ActorMovementState >()
						.Build();
		
		_filter = FilterBuilder
						.Include< ArcadeRigidbody >()
						.Include< ArcadeRigidbodyState >()
						// .Include< Mover >()
						// .Include< MoverState >()
						.Include< ActorMovement >()
						.Include< ActorMovementState >()
						.Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _noStateFilter.Entities ) {
			Set( entity, new ActorMovementState() );
		}

		foreach ( var player in _filter.Entities ) {
			ref var arcadeRigidbody = ref Get< ArcadeRigidbody >( player );
			ref var arcadeRigidbodyState = ref Get< ArcadeRigidbodyState >( player );
			// ref var mover = ref Get< Mover >( player );
			// ref var moverState = ref Get< MoverState >( player );
			ref var movement = ref Get< ActorMovement >( player );
			ref var movementState = ref Get< ActorMovementState >( player );

			// if ( Has< InputAttackHit >( player ) ) {
			// 	CameraShakeHelper.TriggerPlayerDamage( World );
			// }

			movementState.NormalizedHorizontalSpeed = movement.Input.X;
			
			// we apply instant acceleration if needed
			if (movement.InstantAcceleration)
			{
				if (movementState.NormalizedHorizontalSpeed > 0f) { movementState.NormalizedHorizontalSpeed = 1f; }
				if (movementState.NormalizedHorizontalSpeed < 0f) { movementState.NormalizedHorizontalSpeed = -1f; }
				// if (movementState.NormalizedVerticalSpeed > 0f) { movementState.NormalizedVerticalSpeed = 1f; }
				// if (movementState.NormalizedVerticalSpeed < 0f) { movementState.NormalizedVerticalSpeed = -1f; }
			}
			
			// we pass the horizontal force that needs to be applied to the controller.
			float groundAcceleration = movement.SpeedAccelerationOnGround;
			float airAcceleration = movement.SpeedAccelerationInAir;
			
			// if (_controller.Parameters.UseSeparateDecelerationOnGround && (Math.Abs(_horizontalMovement) < InputThreshold))
			// {
			// 	groundAcceleration = _controller.Parameters.SpeedDecelerationOnGround;
			// }
			// if (_controller.Parameters.UseSeparateDecelerationInAir && (Mathf.Abs(_horizontalMovement) < InputThreshold))
			// {
			// 	airAcceleration = _controller.Parameters.SpeedDecelerationInAir;
			// }
			
			float movementFactor = arcadeRigidbodyState.IsCollidingBelow ? groundAcceleration : airAcceleration;
			float horiMovementSpeed = movementState.NormalizedHorizontalSpeed * movement.Speed * movement.SpeedMultiplier;
			// float vertMovementSpeed = _normalizedVerticalSpeed * MovementSpeed * _controller.Parameters.SpeedFactor * MovementSpeedMultiplier * ContextSpeedMultiplier * AbilityMovementSpeedMultiplier * StateSpeedMultiplier * PushSpeedMultiplier;
			
			if (movement.InstantAcceleration)
			{
				// if we are in instant acceleration mode, we just apply our movement speed
				movementState.HorizontalMovementForce = horiMovementSpeed;
				// _verticalMovementForce = vertMovementSpeed;
			}
			else
			{
				// if we are not in instant acceleration mode, we lerp towards our movement speed
				movementState.HorizontalMovementForce = Mathf.Lerp(arcadeRigidbody.Velocity.X, horiMovementSpeed, delta.Milliseconds / 1000f * movementFactor);
				// _verticalMovementForce = Mathf.Lerp(_controller.Speed.y, vertMovementSpeed, Time.deltaTime * movementFactor);
			}
			
			// we handle friction
			// if we have a friction above 1 (mud, water, stuff like that), we divide our speed by that friction
			// if (arcadeRigidbody.Friction > 1)
			// {
			// 	movementState.HorizontalMovementForce =
			// 		movementState.HorizontalMovementForce / arcadeRigidbody.Friction;
			// }

			// if we have a low friction (ice, marbles...) we lerp the speed accordingly
			// if (arcadeRigidbody.Friction is < 1 and > 0)
			// {
			// 	movementState.HorizontalMovementForce = Mathf.Lerp(
			// 		arcadeRigidbody.Velocity.X,
			// 		movementState.HorizontalMovementForce,
			// 		delta.Milliseconds / 1000f * arcadeRigidbody.Friction * 10);
			// }
			
			// we set our newly computed speed to the controller
			arcadeRigidbody.Velocity = new Vector2( movementState.HorizontalMovementForce, arcadeRigidbody.Velocity.Y );
			// mover.Velocity = new Vector2( movementState.HorizontalMovementForce, mover.Velocity.Y );
		}
	}
	
	/// <summary>
	/// add an instant force impulse to the rigidbody using its mass. force is an acceleration in pixels per second per second. The
	/// force is multiplied by 100000 to make the values more reasonable to use.
	/// </summary>
	/// <param name="force">Force.</param>
	public void AddImpulse( ref ArcadeRigidbody arcadeRigidbody, Vector2 force, float deltaTime)
	{
		if (!arcadeRigidbody.IsImmovable)
			arcadeRigidbody.Velocity += force * 100000 * (arcadeRigidbody.InverseMass * deltaTime * deltaTime);
	}
	
}
