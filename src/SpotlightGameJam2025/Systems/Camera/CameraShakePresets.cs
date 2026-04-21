using System.Numerics;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

/// <summary>
/// Predefined camera shake presets for common game events.
/// </summary>
public static class CameraShakePresets {
	
	/// <summary>
	/// Heavy explosion shake with strong position and rotation effects.
	/// </summary>
	public static CameraShake Explosion => new CameraShake {
		Shake = ECameraShakeType.EaseOut,
		Noise = ECameraShakeNoiseType.Perlin,
		MoveExtents = new Vector2( 12f, 12f ),
		RotateExtents = 0.3f,
		Speed = 35f,
		Duration = 0.4f
	};
	
	/// <summary>
	/// Light hit or impact shake.
	/// </summary>
	public static CameraShake LightHit => new CameraShake {
		Shake = ECameraShakeType.EaseOut,
		Noise = ECameraShakeNoiseType.Sin,
		MoveExtents = new Vector2( 3f, 3f ),
		Speed = 20f,
		Duration = 0.2f
	};
	
	/// <summary>
	/// Medium hit or impact shake.
	/// </summary>
	public static CameraShake MediumHit => new CameraShake {
		Shake = ECameraShakeType.EaseOut,
		Noise = ECameraShakeNoiseType.Perlin,
		MoveExtents = new Vector2( 6f, 6f ),
		RotateExtents = 0.1f,
		Speed = 25f,
		Duration = 0.3f
	};
	
	/// <summary>
	/// Heavy hit or impact shake.
	/// </summary>
	public static CameraShake HeavyHit => new CameraShake {
		Shake = ECameraShakeType.EaseOut,
		Noise = ECameraShakeNoiseType.Perlin,
		MoveExtents = new Vector2( 10f, 10f ),
		RotateExtents = 0.2f,
		Speed = 30f,
		Duration = 0.5f
	};
	
	/// <summary>
	/// Continuous rumble effect (requires manual stop).
	/// </summary>
	public static CameraShake Rumble => new CameraShake {
		Shake = ECameraShakeType.Constant,
		Noise = ECameraShakeNoiseType.Perlin,
		MoveExtents = new Vector2( 2f, 2f ),
		Speed = 12f,
		Duration = -1f  // Loop - must be manually stopped
	};
	
	/// <summary>
	/// Earthquake effect with sustained shaking.
	/// </summary>
	public static CameraShake Earthquake => new CameraShake {
		Shake = ECameraShakeType.Constant,
		Noise = ECameraShakeNoiseType.Perlin,
		MoveExtents = new Vector2( 4f, 4f ),
		RotateExtents = 0.05f,
		Speed = 15f,
		Duration = 2f
	};
	
	/// <summary>
	/// Pulsing effect that eases in and out.
	/// </summary>
	public static CameraShake Pulse => new CameraShake {
		Shake = ECameraShakeType.EaseInOut,
		Noise = ECameraShakeNoiseType.Sin,
		MoveExtents = new Vector2( 8f, 8f ),
		Speed = 25f,
		Duration = 1f
	};
	
	/// <summary>
	/// Rapid vibration effect.
	/// </summary>
	public static CameraShake Vibration => new CameraShake {
		Shake = ECameraShakeType.Constant,
		Noise = ECameraShakeNoiseType.Sin,
		MoveExtents = new Vector2( 1f, 1f ),
		Speed = 40f,
		Duration = 0.3f
	};
	
	/// <summary>
	/// Gentle sway effect.
	/// </summary>
	public static CameraShake Sway => new CameraShake {
		Shake = ECameraShakeType.EaseInOut,
		Noise = ECameraShakeNoiseType.Perlin,
		MoveExtents = new Vector2( 3f, 3f ),
		Speed = 8f,
		Duration = 1.5f
	};
	
	/// <summary>
	/// Landing impact from jumping.
	/// </summary>
	public static CameraShake Landing => new CameraShake {
		Shake = ECameraShakeType.EaseOut,
		Noise = ECameraShakeNoiseType.Sin,
		MoveExtents = new Vector2( 4f, 6f ),  // More vertical shake
		Speed = 25f,
		Duration = 0.25f
	};
	
	/// <summary>
	/// Boss roar or intimidation effect.
	/// </summary>
	public static CameraShake BossRoar => new CameraShake {
		Shake = ECameraShakeType.EaseInOut,
		Noise = ECameraShakeNoiseType.Perlin,
		MoveExtents = new Vector2( 10f, 10f ),
		RotateExtents = 0.15f,
		Speed = 20f,
		Duration = 0.8f
	};
	
	/// <summary>
	/// Damage taken by player.
	/// </summary>
	public static CameraShake PlayerDamage => new CameraShake {
		Shake = ECameraShakeType.EaseOut,
		Noise = ECameraShakeNoiseType.Sin,
		MoveExtents = new Vector2( 5f, 5f ),
		Speed = 30f,
		Duration = 0.2f
	};
	
	/// <summary>
	/// Power-up collection effect.
	/// </summary>
	public static CameraShake PowerUp => new CameraShake {
		Shake = ECameraShakeType.EaseOut,
		Noise = ECameraShakeNoiseType.Sin,
		MoveExtents = new Vector2( 6f, 6f ),
		RotateExtents = 0.1f,
		Speed = 20f,
		Duration = 0.4f
	};
	
	/// <summary>
	/// Create a custom shake with specified parameters.
	/// </summary>
	/// <param name="moveExtents">Position shake magnitude</param>
	/// <param name="rotateExtents">Rotation shake magnitude (in radians)</param>
	/// <param name="speed">Shake speed/frequency</param>
	/// <param name="duration">Duration in seconds (-1 for loop)</param>
	/// <param name="shakeType">Type of shake envelope</param>
	/// <param name="noiseType">Type of noise to use</param>
	public static CameraShake Custom(
		Vector2 moveExtents,
		float rotateExtents = 0f,
		float speed = 20f,
		float duration = 0.5f,
		ECameraShakeType shakeType = ECameraShakeType.EaseOut,
		ECameraShakeNoiseType noiseType = ECameraShakeNoiseType.Perlin
	) => new CameraShake {
		Shake = shakeType,
		Noise = noiseType,
		MoveExtents = moveExtents,
		RotateExtents = rotateExtents,
		Speed = speed,
		Duration = duration
	};
	
}

