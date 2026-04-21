using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;


namespace SpotlightGameJam2025.Components;

public readonly record struct MainCamera;

public record struct Camera;

public record struct CameraViewport( Point2 Size );
public record struct CameraBounds( RectangleF Value );
public record struct CameraInset( float Left = 0f, float Right = 0f, float Top = 0f, float Bottom = 0f );

public record struct CameraTransformMatrix( Matrix3x2 Value );
public record struct CameraInverseTransformMatrix( Matrix3x2 Value );
public record struct CameraProjectionMatrix( Matrix4x4 Value );
public record struct CameraProjectionMatrix2D( Matrix3x2 Value );
public record struct CameraViewProjectionMatrix( Matrix4x4 Value );


public enum ECameraInBoundsTestingBasis {
	Transform,
	BoxCollider,
	Sprite
}

public record struct CameraInBoundsSensor( ECameraInBoundsTestingBasis Basis );


public enum CameraStyle
{
	LockOn,
	CameraWindow
}

public enum FollowCameraMeasurement
{
	/// <summary>
	/// Size is measured in pixel.
	/// Does not change with the Camera <see cref="Camera.Bounds"/> and <see cref="Camera.Zoom"/> level.
	/// </summary>
	FixedPixel,
	/// <summary>
	/// Size is measured in % of Camera <see cref="Camera.Bounds"/>.
	/// Where 1.0f equals the whole Camera Size and 0.5f is half the Camera size.
	/// Scales automatically with the Camera <see cref="Camera.Bounds"/> and <see cref="Camera.Zoom"/> level.
	/// </summary>
	ScaledCameraBounds
}

public record struct FollowCamera( Entity? Target, CameraStyle CameraStyle = CameraStyle.LockOn, float FollowLerp = 0.1f, Vector2 FocusOffset = default, RectangleF Deadzone = default, FollowCameraMeasurement DeadzoneMeasurement = FollowCameraMeasurement.ScaledCameraBounds );
public record struct FollowCameraState( Vector2 DesiredPositionDelta, RectangleF WorldSpaceDeadzone );


/// <summary>
/// Which type of shake to use.
/// </summary>
public enum ECameraShakeType {
	Constant,
	EaseIn,
	EaseOut,
	EaseInOut
}

/// <summary>
/// Which type of noise to apply.
/// </summary>
public enum ECameraShakeNoiseType {
	Perlin,
	Sin
}

public record struct CameraShake(
	ECameraShakeType Shake = ECameraShakeType.EaseOut,
	ECameraShakeNoiseType Noise = ECameraShakeNoiseType.Perlin,
	Vector2 MoveExtents = default,
	float RotateExtents = 0f,
	float Speed = 3f,
	float Duration = 0.25f );

/// <summary>
/// Runtime state for camera shake. This component is automatically added when a shake is active.
/// </summary>
public record struct CameraShakeState {
	
	/// <summary>
	/// Internal seed for variable shake amounts.
	/// </summary>
	public Vector2 Seed;
	
	/// <summary>
	/// The start time of this shake.
	/// </summary>
	public float StartTime;
	
	/// <summary>
	/// The elapsed time since shake started.
	/// </summary>
	public float ElapsedTime;
	
	/// <summary>
	/// Whether this shake is a loop.
	/// </summary>
	public bool IsLoop;
	
	/// <summary>
	/// Whether this shake is marked for removal.
	/// </summary>
	public bool IsFinished;
	
}	
								  