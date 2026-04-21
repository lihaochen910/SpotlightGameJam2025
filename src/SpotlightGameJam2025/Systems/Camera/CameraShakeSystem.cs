using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

public sealed class CameraShakeSystem : MoonTools.ECS.System {

	private readonly Filter _mainCameraFilter;
	private readonly Filter _cameraShakeFilter;

	/// <summary>
	/// How long to transition out, in seconds.
	/// </summary>
	private const float TransitionDuration = 1.0f;

	/// <summary>
	/// How high to value the seed range.
	/// </summary>
	private const float SeedRange = 1000.0f;

	public CameraShakeSystem( World world ) : base( world ) {
		_mainCameraFilter = FilterBuilder
							.Include< MainCamera >()
							.Include< Camera >()
							.Include< Components.Transform >()
							.Build();
		
		_cameraShakeFilter = FilterBuilder
							 .Include< CameraShake >()
							 .Build();
	}

	public override void Update( TimeSpan delta ) {
		if ( _mainCameraFilter.Empty ) {
			return;
		}

		var deltaSeconds = (float)delta.TotalSeconds;
		var mainCameraEntity = _mainCameraFilter.NthEntity( 0 );
		ref var cameraTransform = ref Get< Components.Transform >( mainCameraEntity );

		// Store original camera transform
		var originalPosition = cameraTransform.Position;
		var originalRotation = cameraTransform.Rotation;

		// Accumulate all shake offsets
		Vector2 totalPositionOffset = Vector2.Zero;
		float totalRotationOffset = 0f;

		// Track entities to destroy
		var entitiesToDestroy = new List<Entity>();

		foreach ( var entity in _cameraShakeFilter.Entities ) {
			ref var cameraShake = ref Get< CameraShake >( entity );
			
			// Initialize state if not present
			if ( !Has< CameraShakeState >( entity ) ) {
				InitializeShakeState( entity, ref cameraShake );
			}

			ref var state = ref Get< CameraShakeState >( entity );
			
			// Update elapsed time
			state.ElapsedTime += deltaSeconds;

			// Check if shake is done
			if ( IsDone( ref cameraShake, ref state ) ) {
				state.IsFinished = true;
				entitiesToDestroy.Add( entity );
				continue;
			}

			// Compute shake matrix and apply to camera
			var (posOffset, rotOffset) = ComputeShakeOffset( ref cameraShake, ref state );
			totalPositionOffset += posOffset;
			totalRotationOffset += rotOffset;
		}

		// Apply accumulated shake to camera
		cameraTransform.Position = originalPosition + totalPositionOffset;
		cameraTransform.Rotation = originalRotation + totalRotationOffset;

		// Destroy finished shakes
		foreach ( var entity in entitiesToDestroy ) {
			Destroy( entity );
		}
	}

	/// <summary>
	/// Initialize shake state for a new shake entity.
	/// </summary>
	private void InitializeShakeState( Entity entity, ref CameraShake shake ) {
		var state = new CameraShakeState {
			Seed = new Vector2(
				Mathf.NextFloat() * SeedRange,
				Mathf.NextFloat() * SeedRange
			),
			StartTime = 0f,
			ElapsedTime = 0f,
			IsLoop = shake.Duration < 0f,
			IsFinished = false
		};

		// If loop, ease in
		if ( state.IsLoop ) {
			shake = shake with { Duration = TransitionDuration };
		}

		Set( entity, state );
	}

	/// <summary>
	/// Check if the shake is done.
	/// </summary>
	private bool IsDone( ref CameraShake shake, ref CameraShakeState state ) {
		if ( state.IsLoop ) {
			return false;
		}
		
		return GetT( ref shake, ref state ) >= 1.0f;
	}

	/// <summary>
	/// Compute the current time value (0-1) for the shake.
	/// </summary>
	private float GetT( ref CameraShake shake, ref CameraShakeState state ) {
		if ( shake.Duration <= 0f ) {
			return 0f;
		}
		
		float t = Mathf.Clamp( state.ElapsedTime / shake.Duration, 0.0f, 1.0f );
		return ApplyEaseOutSin( 0.0f, 1.0f, t );
	}

	/// <summary>
	/// Apply basic ease out (sin).
	/// </summary>
	private float ApplyEaseOutSin( float start, float end, float value ) {
		return (end - start) * MathF.Sin( (value / 1.0f) * (MathF.PI / 2.0f) ) + start;
	}

	/// <summary>
	/// Compute the shake offset for position and rotation.
	/// </summary>
	private (Vector2 position, float rotation) ComputeShakeOffset( ref CameraShake shake, ref CameraShakeState state ) {
		// Current noise input based on time and seed
		float currentF = shake.Speed * state.ElapsedTime;
		Vector2 current = new Vector2( currentF, currentF ) + state.Seed;
		
		// Adjust extents based on shake type
		Vector2 adjustedMove = AdjustExtents( shake.MoveExtents, shake.Shake, ref shake, ref state );
		float adjustedRotate = AdjustExtentsScalar( shake.RotateExtents, shake.Shake, ref shake, ref state );

		Vector2 pos = Vector2.Zero;
		if ( shake.MoveExtents != Vector2.Zero ) {
			pos = ApplyNoise( current, adjustedMove, shake.Noise );
		}

		float rot = 0f;
		if ( shake.RotateExtents != 0f ) {
			// For rotation, use the X component of the noise
			rot = ApplyNoiseScalar( current.X, adjustedRotate, shake.Noise );
		}

		return (pos, rot);
	}

	/// <summary>
	/// Adjust extents based on a shake type.
	/// </summary>
	private Vector2 AdjustExtents( Vector2 extents, ECameraShakeType shakeType, ref CameraShake shake, ref CameraShakeState state ) {
		float t = GetT( ref shake, ref state );
		
		switch ( shakeType ) {
			case ECameraShakeType.Constant:
				return extents;
			case ECameraShakeType.EaseIn:
				return Vector2.Lerp( Vector2.Zero, extents, t );
			case ECameraShakeType.EaseOut:
				return Vector2.Lerp( extents, Vector2.Zero, t );
			case ECameraShakeType.EaseInOut:
				if ( t < 0.5f ) {
					return Vector2.Lerp( Vector2.Zero, extents, t * 2f );
				} else {
					return Vector2.Lerp( extents, Vector2.Zero, (t - 0.5f) * 2f );
				}
		}
		
		return extents;
	}

	/// <summary>
	/// Adjust extents for scalar values based on a shake type.
	/// </summary>
	private float AdjustExtentsScalar( float extent, ECameraShakeType shakeType, ref CameraShake shake, ref CameraShakeState state ) {
		float t = GetT( ref shake, ref state );
		
		switch ( shakeType ) {
			case ECameraShakeType.Constant:
				return extent;
			case ECameraShakeType.EaseIn:
				return Mathf.Lerp( 0f, extent, t );
			case ECameraShakeType.EaseOut:
				return Mathf.Lerp( extent, 0f, t );
			case ECameraShakeType.EaseInOut:
				if ( t < 0.5f ) {
					return Mathf.Lerp( 0f, extent, t * 2f );
				} else {
					return Mathf.Lerp( extent, 0f, (t - 0.5f) * 2f );
				}
		}
		
		return extent;
	}

	/// <summary>
	/// Apply noise to a given target vector.
	/// </summary>
	private Vector2 ApplyNoise( Vector2 target, Vector2 amplitude, ECameraShakeNoiseType noiseType ) {
		switch ( noiseType ) {
			case ECameraShakeNoiseType.Sin:
				float x = amplitude.X * MathF.Sin( target.X );
				float y = amplitude.Y * MathF.Sin( target.Y );
				return new Vector2( x, y );
			
			case ECameraShakeNoiseType.Perlin:
				float px = amplitude.X * 2.0f * (PerlinNoise( target.X, target.X ) - 0.5f);
				float py = amplitude.Y * 2.0f * (PerlinNoise( target.Y, target.Y ) - 0.5f);
				return new Vector2( px, py );
		}
		
		return target;
	}

	/// <summary>
	/// Apply noise to a scalar value.
	/// </summary>
	private float ApplyNoiseScalar( float target, float amplitude, ECameraShakeNoiseType noiseType ) {
		switch ( noiseType ) {
			case ECameraShakeNoiseType.Sin:
				return amplitude * MathF.Sin( target );
			
			case ECameraShakeNoiseType.Perlin:
				return amplitude * 2.0f * (PerlinNoise( target, target ) - 0.5f);
		}
		
		return target;
	}

	/// <summary>
	/// Simple Perlin noise implementation. Returns a value between 0 and 1.
	/// This is a simplified version for camera shake effects.
	/// </summary>
	private float PerlinNoise( float x, float y ) {
		// Use a simple hash-based noise for camera shake
		// This provides pseudo-random values between 0 and 1
		int xi = Mathf.FloorToInt( x );
		int yi = Mathf.FloorToInt( y );
		float xf = x - xi;
		float yf = y - yi;

		// Fade curves
		float u = Fade( xf );
		float v = Fade( yf );

		// Hash coordinates of the 4 square corners
		float n00 = DotGridGradient( xi, yi, x, y );
		float n10 = DotGridGradient( xi + 1, yi, x, y );
		float n01 = DotGridGradient( xi, yi + 1, x, y );
		float n11 = DotGridGradient( xi + 1, yi + 1, x, y );

		// Interpolate
		float x1 = Mathf.Lerp( n00, n10, u );
		float x2 = Mathf.Lerp( n01, n11, u );
		float result = Mathf.Lerp( x1, x2, v );

		// Map from [-1, 1] to [0, 1]
		return (result + 1f) * 0.5f;
	}

	/// <summary>
	/// Fade function for Perlin noise (6t^5 - 15t^4 + 10t^3).
	/// </summary>
	private float Fade( float t ) {
		return t * t * t * (t * (t * 6f - 15f) + 10f);
	}

	/// <summary>
	/// Compute dot product between distance and gradient vectors.
	/// </summary>
	private float DotGridGradient( int ix, int iy, float x, float y ) {
		// Get gradient from hash
		var gradient = GetGradient( ix, iy );
		
		// Compute distance vector
		float dx = x - ix;
		float dy = y - iy;

		// Compute dot product
		return dx * gradient.X + dy * gradient.Y;
	}

	/// <summary>
	/// Get a pseudo-random gradient vector for given integer coordinates.
	/// </summary>
	private Vector2 GetGradient( int ix, int iy ) {
		// Simple hash function
		uint hash = (uint)((ix * 374761393) + (iy * 668265263));
		hash = (hash ^ (hash >> 13)) * 1274126177u;
		
		// Convert to angle
		float angle = (hash & 0xFF) * (2f * MathF.PI / 256f);
		
		return new Vector2( MathF.Cos( angle ), MathF.Sin( angle ) );
	}
	
}
