using System.Numerics;
using System.Runtime.CompilerServices;
using Nez;


namespace SpotlightGameJam2025.Utilities;

public static class VectorExt {
	
	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static Vector3 ToVector3(this Vector2 vector) => new(vector.X, vector.Y, 0);
	
	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static Vector2 ToVector2(this Vector3 vector) => new(vector.X, vector.Y);

	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static bool IsZero( this Vector2 vector ) {
		return Mathf.IsZero( vector.X ) && Mathf.IsZero( vector.Y );
	}
	
	/// <summary>
	/// rounds the x and y values
	/// </summary>
	/// <param name="vec">Vec.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Round(this Vector2 vec)
	{
		return new Vector2(Mathf.Round(vec.X), Mathf.Round(vec.Y));
	}

	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static Vector3 ToEuler( this Quaternion q ) {
		// These formulas convert a quaternion to Euler angles.
		// They are a bit complex, but standard.
		// Be aware of gimbal lock issues in certain orientations.
		Vector3 euler = new Vector3();

		// Roll (Z-axis rotation)
		double sinr_cosp = 2 * ( q.W * q.Z + q.X * q.Y );
		double cosr_cosp = 1 - 2 * ( q.Y * q.Y + q.Z * q.Z );
		euler.Z = ( float ) Math.Atan2( sinr_cosp, cosr_cosp );

		// Pitch (Y-axis rotation)
		double sinp = 2 * ( q.W * q.Y - q.Z * q.X );
		if ( Math.Abs( sinp ) >= 1 )
			euler.Y = ( float ) Math.CopySign( Math.PI / 2, sinp ); // Use 90 degrees if locked
		else
			euler.Y = ( float ) Math.Asin( sinp );

		// Yaw (X-axis rotation)
		double siny_cosp = 2 * ( q.W * q.X + q.Y * q.Z );
		double cosy_cosp = 1 - 2 * ( q.X * q.X + q.Y * q.Y );
		euler.X = ( float ) Math.Atan2( siny_cosp, cosy_cosp );

		// Convert radians to degrees for ImGui display
		return euler * 180f / ( float ) Math.PI;
	}
	
	/// <summary>
	/// flips the x/y values and inverts the y to get the perpendicular
	/// </summary>
	/// <param name="original">Original.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Perpendicular(Vector2 original)
	{
		return new Vector2(-original.Y, original.X);
	}
	
	/// <summary>
	/// returns the vector perpendicular to the passed in vectors
	/// </summary>
	/// <param name="first">First.</param>
	/// <param name="second">Second.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Perpendicular(ref Vector2 first, ref Vector2 second)
	{
		return new Vector2(-1f * (second.Y - first.Y), second.X - first.X);
	}
	
	/// <summary>
	/// temporary workaround to Vector2.Normalize screwing up the 0,0 vector
	/// </summary>
	/// <param name="vec">Vec.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Normalize(ref Vector2 vec)
	{
		var magnitude = Mathf.Sqrt((vec.X * vec.X) + (vec.Y * vec.Y));
		if (magnitude > Mathf.Epsilon)
			vec /= magnitude;
		else
			vec.X = vec.Y = 0;
	}
	
	/// <summary>
	/// Creates a new <see cref="Vector2"/> that contains a transformation of 2d-vector by the specified <see cref="Matrix"/>.
	/// </summary>
	/// <param name="position">Source <see cref="Vector2"/>.</param>
	/// <param name="matrix">The transformation <see cref="Matrix"/>.</param>
	/// <param name="result">Transformed <see cref="Vector2"/> as an output parameter.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Transform(ref Vector2 position, ref Matrix3x2 matrix, out Vector2 result)
	{
		var x = (position.X * matrix.M11) + (position.Y * matrix.M21) + matrix.M31;
		var y = (position.X * matrix.M12) + (position.Y * matrix.M22) + matrix.M32;
		result.X = x;
		result.Y = y;
	}
	
	/// <summary>
	/// Apply transformation on vectors within array of <see cref="Vector2"/> by the specified <see cref="Matrix"/> and places the results in an another array.
	/// </summary>
	/// <param name="sourceArray">Source array.</param>
	/// <param name="sourceIndex">The starting index of transformation in the source array.</param>
	/// <param name="matrix">The transformation <see cref="Matrix"/>.</param>
	/// <param name="destinationArray">Destination array.</param>
	/// <param name="destinationIndex">The starting index in the destination array, where the first <see cref="Vector2"/> should be written.</param>
	/// <param name="length">The number of vectors to be transformed.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Transform(Vector2[] sourceArray, int sourceIndex, ref Matrix3x2 matrix,
								 Vector2[] destinationArray, int destinationIndex, int length)
	{
		for (var i = 0; i < length; i++)
		{
			var position = sourceArray[sourceIndex + i];
			var destination = destinationArray[destinationIndex + i];
			destination.X = (position.X * matrix.M11) + (position.Y * matrix.M21) + matrix.M31;
			destination.Y = (position.X * matrix.M12) + (position.Y * matrix.M22) + matrix.M32;
			destinationArray[destinationIndex + i] = destination;
		}
	}


	/// <summary>
	/// Apply transformation on all vectors within array of <see cref="Vector2"/> by the specified <see cref="Matrix"/> and places the results in an another array.
	/// </summary>
	/// <param name="sourceArray">Source array.</param>
	/// <param name="matrix">The transformation <see cref="Matrix"/>.</param>
	/// <param name="destinationArray">Destination array.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Transform(Vector2[] sourceArray, ref Matrix3x2 matrix, Vector2[] destinationArray)
	{
		Transform(sourceArray, 0, ref matrix, destinationArray, 0, sourceArray.Length);
	}
	
}
