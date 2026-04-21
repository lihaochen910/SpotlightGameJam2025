using System.Numerics;


namespace SpotlightGameJam2025.Components;

/// <param name="MassThreshold">当SupportMass达到或超过此值时，将向反方向移动</param>
/// <param name="MassRatio"></param>
public record struct Platform( float MassThreshold, float MassRatio, float DownwardThreshold = 1.5f );
public record struct PlatformHeight( float Value = 0f );
public record struct PlatformHeightWidget( int Id );
public record struct PlatformController( float Speed, float RuntimeVelocity = 0f );
public record struct PlatformSprite( Vector2 Offset );


public record struct MovingPlatform( float DetectY );


public record struct Mass( float Value );
public record struct MassSensor( float SupportMass );


public record struct BinaryTorrent( float Speed, float Height = 0f );
