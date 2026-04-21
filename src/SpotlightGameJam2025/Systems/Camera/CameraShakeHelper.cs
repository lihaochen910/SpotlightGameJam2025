using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

/// <summary>
/// Helper class for easily triggering camera shakes from game code.
/// </summary>
public static class CameraShakeHelper {
	
	/// <summary>
	/// Trigger a camera shake effect by creating a new shake entity.
	/// </summary>
	/// <param name="world">The ECS world</param>
	/// <param name="shake">The shake configuration</param>
	/// <returns>The created shake entity (can be used to stop the shake early)</returns>
	public static Entity TriggerShake( World world, CameraShake shake ) {
		var entity = world.CreateEntity();
		world.Set( entity, shake );
		return entity;
	}
	
	/// <summary>
	/// Trigger a preset camera shake effect.
	/// </summary>
	/// <param name="world">The ECS world</param>
	/// <param name="preset">The preset shake configuration</param>
	/// <returns>The created shake entity</returns>
	public static Entity TriggerPreset( World world, CameraShake preset ) {
		return TriggerShake( world, preset );
	}
	
	/// <summary>
	/// Trigger an explosion shake effect.
	/// </summary>
	public static Entity TriggerExplosion( World world ) {
		return TriggerShake( world, CameraShakePresets.Explosion );
	}
	
	/// <summary>
	/// Trigger a light hit shake effect.
	/// </summary>
	public static Entity TriggerLightHit( World world ) {
		return TriggerShake( world, CameraShakePresets.LightHit );
	}
	
	/// <summary>
	/// Trigger a medium hit shake effect.
	/// </summary>
	public static Entity TriggerMediumHit( World world ) {
		return TriggerShake( world, CameraShakePresets.MediumHit );
	}
	
	/// <summary>
	/// Trigger a heavy hit shake effect.
	/// </summary>
	public static Entity TriggerHeavyHit( World world ) {
		return TriggerShake( world, CameraShakePresets.HeavyHit );
	}
	
	/// <summary>
	/// Start a rumble effect (must be manually stopped).
	/// </summary>
	/// <returns>The rumble entity - call StopShake() to stop it</returns>
	public static Entity StartRumble( World world ) {
		return TriggerShake( world, CameraShakePresets.Rumble );
	}
	
	/// <summary>
	/// Trigger an earthquake effect.
	/// </summary>
	public static Entity TriggerEarthquake( World world ) {
		return TriggerShake( world, CameraShakePresets.Earthquake );
	}
	
	/// <summary>
	/// Trigger a pulse effect.
	/// </summary>
	public static Entity TriggerPulse( World world ) {
		return TriggerShake( world, CameraShakePresets.Pulse );
	}
	
	/// <summary>
	/// Trigger a vibration effect.
	/// </summary>
	public static Entity TriggerVibration( World world ) {
		return TriggerShake( world, CameraShakePresets.Vibration );
	}
	
	/// <summary>
	/// Trigger a sway effect.
	/// </summary>
	public static Entity TriggerSway( World world ) {
		return TriggerShake( world, CameraShakePresets.Sway );
	}
	
	/// <summary>
	/// Trigger a landing impact effect.
	/// </summary>
	public static Entity TriggerLanding( World world ) {
		return TriggerShake( world, CameraShakePresets.Landing );
	}
	
	/// <summary>
	/// Trigger a boss roar effect.
	/// </summary>
	public static Entity TriggerBossRoar( World world ) {
		return TriggerShake( world, CameraShakePresets.BossRoar );
	}
	
	/// <summary>
	/// Trigger a player damage effect.
	/// </summary>
	public static Entity TriggerPlayerDamage( World world ) {
		return TriggerShake( world, CameraShakePresets.PlayerDamage );
	}
	
	/// <summary>
	/// Trigger a power-up collection effect.
	/// </summary>
	public static Entity TriggerPowerUp( World world ) {
		return TriggerShake( world, CameraShakePresets.PowerUp );
	}
	
	/// <summary>
	/// Stop a camera shake effect immediately by destroying the shake entity.
	/// </summary>
	/// <param name="world">The ECS world</param>
	/// <param name="shakeEntity">The shake entity to stop</param>
	public static void StopShake( World world, Entity shakeEntity ) {
		if ( world.Has<CameraShake>( shakeEntity ) ) {
			world.Destroy( shakeEntity );
		}
	}
	
	/// <summary>
	/// Stop all active camera shake effects.
	/// </summary>
	/// <param name="world">The ECS world</param>
	public static void StopAllShakes( World world ) {
		var filter = world.FilterBuilder
					 .Include<CameraShake>()
					 .Build();
		
		foreach ( var entity in filter.Entities ) {
			world.Destroy( entity );
		}
	}
	
	/// <summary>
	/// Create a custom camera shake with quick parameters.
	/// </summary>
	/// <param name="world">The ECS world</param>
	/// <param name="intensity">Overall shake intensity (0-20 typical range)</param>
	/// <param name="duration">Duration in seconds</param>
	/// <param name="withRotation">Include rotation shake</param>
	/// <returns>The created shake entity</returns>
	public static Entity TriggerCustom( 
		World world, 
		float intensity = 5f, 
		float duration = 0.3f,
		bool withRotation = false 
	) {
		var shake = new CameraShake {
			Shake = ECameraShakeType.EaseOut,
			Noise = ECameraShakeNoiseType.Perlin,
			MoveExtents = new Vector2( intensity, intensity ),
			RotateExtents = withRotation ? intensity * 0.02f : 0f,
			Speed = 20f,
			Duration = duration
		};
		
		return TriggerShake( world, shake );
	}
	
}

