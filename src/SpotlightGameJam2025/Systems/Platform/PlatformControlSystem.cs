using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

public sealed class PlatformControlSystem : MoonTools.ECS.System {

	private readonly Filter _filter;

	public PlatformControlSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< Platform >()
				  .Include< PlatformController >()
				  .Include< PlatformHeight >()
				  // .Include< ArcadeRigidbody >()
				  .Include< MassSensor >()
				  .Include< BoxCollider >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		var deltaTime = delta.Milliseconds / 1000f;
		foreach ( var entity in _filter.Entities ) {
			ref var platform = ref Get< Platform >( entity );
			ref var platformController = ref Get< PlatformController >( entity );
			ref var platformHeight = ref Get< PlatformHeight >( entity );
			// ref var arcadeRigidbody = ref Get< ArcadeRigidbody >( entity );
			ref var massSensor = ref Get< MassSensor >( entity );
			
			// Calculate movement based on mass sensor readings
			float massRatio = massSensor.SupportMass / platform.MassThreshold;
			float targetVerticalVelocity = 0f;
			
			if (massRatio < platform.MassRatio) {
				// Platform moves up when support mass is below threshold
				// Speed decreases as mass approaches threshold (inverse relationship)
				float speedMultiplier = 1.0f - massRatio; // 1.0 when no mass, 0.0 when at threshold
				targetVerticalVelocity = -platformController.Speed * speedMultiplier; // Negative Y is up
			}
			else {
				// Platform moves down when support mass exceeds threshold
				// You can adjust the multiplier (1.5f) to control when downward movement starts
				// float downwardThreshold = 1.5f; // Platform starts moving down at 1.5x threshold
				if (massRatio >= platform.DownwardThreshold) {
					// Speed increases as mass exceeds the downward threshold
					float excessRatio = (massRatio - platform.DownwardThreshold) / platform.DownwardThreshold;
					targetVerticalVelocity = platformController.Speed * Math.Min(excessRatio, 1.0f); // Positive Y is down
				}
				// If between 1.0 and downward threshold, platform stays stationary
			}
			
			// Apply the calculated velocity to the rigidbody
			// arcadeRigidbody.Velocity = new Vector2( arcadeRigidbody.Velocity.X, targetVerticalVelocity );
			// arcadeRigidbody.Velocity = new Vector2( -targetVerticalVelocity, 0f );

			platformHeight.Value -= targetVerticalVelocity / 100f * deltaTime;
			platformController.RuntimeVelocity = targetVerticalVelocity;
		}
	}

}
