using System.Numerics;


namespace SpotlightGameJam2025.Components;

public record struct Transform {

	public Vector2 Position { get; set; }
	public float Rotation { get; set; }
	public Vector2 Scale { get; set; }

	public Transform() {
		Position = Vector2.Zero;
		Rotation = 0;
		Scale = Vector2.One;
	}

	public Transform( Vector2 position, float rotation = 0f, Vector2 scale = default ) {
		Position = position;
		Rotation = rotation;
		Scale = scale;
	}
	
}

public record struct TransformMatrix(Matrix3x2 Value);
