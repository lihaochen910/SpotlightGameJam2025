using System.Numerics;
using System.Runtime.InteropServices;
using Foster.Framework;


namespace SpotlightGameJam2025.Components;

public record struct Sprite( int SpriteId );
public record struct SpriteTintColor( Color Value );
public record struct SpriteMaterial( int? Id = null );

[StructLayout(LayoutKind.Sequential)]
public struct SpriteNoiseAnimatedUniforms
{
	public float Distortion; // Range(0,1)
	public float Alpha;      // Range(0,1) 
	public float Time;       // Time value for animation
	public float _Padding;   // Padding for 16-byte alignment
}

[StructLayout(LayoutKind.Sequential)]
public struct SpriteCompressionFXUniforms
{
	public float Distortion; // Range(0,1)
	public float Alpha;      // Range(0,1) 
	public Vector4 Time;       // Time value for animation
	public float _Padding;   // Padding for 16-byte alignment
}
public record struct SpriteEffectNoiseAnimated( float Distortion = 1f, int MaterialId = -1 );


public record struct SpriteAnimationState(
	int AnimationNameId,
	float AnimationTime,
	bool Loop,
	float AnimationSpeed = 1f,
	float NormalizedTime = 0f,
	float Time = 0f,
	int FrameIndex = 0 ) {
	public void SetAnimation( string animation, bool loop = false ) {
		AnimationNameId = RefValueStorage< string >.GetID( animation );
		AnimationTime = 0f;
		NormalizedTime = 0f;
		Time = 0f;
		Loop = loop;
	}
	
}

public record struct DestroyWhenSpriteAnimationFinish;

public record struct CircleShape( float Radius, int Step, Color Color );
