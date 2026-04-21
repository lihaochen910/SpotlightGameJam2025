using System.Numerics;
using System.Runtime.CompilerServices;
using Foster.Framework;


namespace Nez;

public static class Mathf {
	
	public const float Epsilon = 0.00001f;
	public const float Deg2Rad = 0.0174532924f;
	public const float Rad2Deg = 57.29578f;
	
	public const float Pi = 3.1415927f;
	
	/// <summary>
	/// Represents the value of pi divided by two(1.57079637).
	/// </summary>
	public const float PiOver2 = (float)(Math.PI / 2.0);
	
	/// <summary>
	/// Represents the value of pi times two(6.28318548).
	/// </summary>
	public const float TwoPi = (float)(Math.PI * 2.0);
	
	private static System.Random RNG = new System.Random(Environment.TickCount);
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Round(float f)
	{
		return (float)Math.Round(f);
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Ceil(float f)
	{
		return (float)Math.Ceiling(f);
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int CeilToInt(float f)
	{
		return (int)Math.Ceiling((double)f);
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Floor(float f)
	{
		return (float)Math.Floor(f);
	}
	
	/// <summary>
	/// rounds value to the nearest number in steps of roundToNearest. Ex: found 127 to nearest 5 results in 125
	/// </summary>
	/// <returns>The to nearest.</returns>
	/// <param name="value">Value.</param>
	/// <param name="roundToNearest">Round to nearest.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float RoundToNearest(float value, float roundToNearest)
	{
		return Round(value / roundToNearest) * roundToNearest;
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Clamp(float value, float min, float max)
	{
		if (value < min)
			return min;

		if (value > max)
			return max;

		return value;
	}
	
	/// <summary>
	/// Restricts a value to be within a specified range.
	/// </summary>
	/// <param name="value">The value to clamp.</param>
	/// <param name="min">The minimum value. If <c>value</c> is less than <c>min</c>, <c>min</c> will be returned.</param>
	/// <param name="max">The maximum value. If <c>value</c> is greater than <c>max</c>, <c>max</c> will be returned.</param>
	/// <returns>The clamped value.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Clamp(int value, int min, int max)
	{
		value = (value > max) ? max : value;
		value = (value < min) ? min : value;

		return value;
	}
	
	/// <summary>
	/// Returns the square root
	/// </summary>
	/// <param name="val">Value.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Sqrt(float val)
	{
		return (float)Math.Sqrt(val);
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Pow(float x, float y)
	{
		return (float)Math.Pow(x, y);
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FloorToInt(float f)
	{
		return (int)Math.Floor((double)f);
	}
	
	/// <summary>
	/// returns the minimum of the passed in values
	/// </summary>
	/// <returns>The of.</returns>
	/// <param name="a">The alpha component.</param>
	/// <param name="b">The blue component.</param>
	/// <param name="c">C.</param>
	/// <param name="d">D.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float MinOf(float a, float b, float c, float d)
	{
		return Math.Min(a, Math.Min(b, Math.Min(c, d)));
	}
	
	/// <summary>
	/// returns the maximum of the passed in values
	/// </summary>
	/// <returns>The of.</returns>
	/// <param name="a">The alpha component.</param>
	/// <param name="b">The blue component.</param>
	/// <param name="c">C.</param>
	/// <param name="d">D.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float MaxOf(float a, float b, float c, float d)
	{
		return Math.Max(a, Math.Max(b, Math.Max(c, d)));
	}
	
	/// <summary>
	/// Returns the sine of angle in radians
	/// </summary>
	/// <param name="f">F.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Sin(float f)
	{
		return (float)Math.Sin(f);
	}
	
	/// <summary>
	/// Returns the cosine of angle in radians
	/// </summary>
	/// <param name="f">F.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Cos(float f)
	{
		return (float)Math.Cos(f);
	}
	
	/// <summary>
	/// returns the angle whose tangent is the quotient (y/x) of two specified numbers
	/// </summary>
	/// <param name="y">The y coordinate.</param>
	/// <param name="x">The x coordinate.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Atan2(float y, float x)
	{
		return (float)Math.Atan2(y, x);
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Exp(float power)
	{
		return (float)Math.Exp(power);
	}
	
	/// <summary>
	/// gets a point on the circumference of the circle given its center, radius and angle. 0 degrees is 3 o'clock.
	/// </summary>
	/// <returns>The on circle.</returns>
	/// <param name="circleCenter">Circle center.</param>
	/// <param name="radius">Radius.</param>
	/// <param name="angleInDegrees">Angle in degrees.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 PointOnCircle(Vector2 circleCenter, float radius, float angleInDegrees)
	{
		var radians = ToRadians(angleInDegrees);
		return new Vector2
		{
			X = Cos(radians) * radius + circleCenter.X,
			Y = Sin(radians) * radius + circleCenter.Y
		};
	}
	
	/// <summary>
	/// moves start towards end by shift amount clamping the result. start can be less than or greater than end.
	/// example: start is 2, end is 10, shift is 4 results in 6
	/// </summary>
	/// <param name="start">Start.</param>
	/// <param name="end">End.</param>
	/// <param name="shift">Shift.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Approach(float start, float end, float shift)
	{
		if (start < end)
			return Math.Min(start + shift, end);

		return Math.Max(start - shift, end);
	}
	
	/// <summary>
	/// Calculates the shortest difference between two given angles in degrees
	/// </summary>
	/// <returns>The angle.</returns>
	/// <param name="current">Current.</param>
	/// <param name="target">Target.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float DeltaAngle(float current, float target)
	{
		var num = Repeat(target - current, 360f);
		if (num > 180f)
			num -= 360f;

		return num;
	}


	/// <summary>
	/// Calculates the shortest difference between two given angles given in radians
	/// </summary>
	/// <returns>The angle.</returns>
	/// <param name="current">Current.</param>
	/// <param name="target">Target.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float DeltaAngleRadians(float current, float target)
	{
		var num = Repeat(target - current, 2 * Pi);
		if (num > Pi)
			num -= 2 * Pi;

		return num;
	}
	
	/// <summary>
	/// loops t so that it is never larger than length and never smaller than 0
	/// </summary>
	/// <param name="t">T.</param>
	/// <param name="length">Length.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Repeat(float t, float length)
	{
		return t - Floor(t / length) * length;
	}
	
	/// <summary>
	/// Determines whether a value is zero (regarding a specific tolerance).
	/// </summary>
	/// <param name="value">The value to test.</param>
	/// <param name="epsilon">The tolerance value.</param>
	/// <returns>
	/// <see langword="true"/> if the specified value is zero (within the tolerance); otherwise, 
	/// <see langword="false"/>.
	/// </returns>
	/// <remarks>
	/// A value is zero if |x| &lt; epsilon.
	/// </remarks>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="epsilon"/> is negative or 0.
	/// </exception>
	public static bool IsZero(float value, float epsilon = Epsilon)
	{
		if (epsilon <= 0.0f)
			throw new ArgumentOutOfRangeException(nameof(epsilon), "Epsilon value must be greater than 0.");

		return -epsilon < value && value < epsilon;
	}
	
	/// <summary>
	/// clamps value between 0 and 1
	/// </summary>
	/// <param name="value">Value.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Clamp01(float value)
	{
		if (value < 0f)
			return 0f;

		if (value > 1f)
			return 1f;

		return value;
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Lerp(float from, float to, float t)
	{
		return from + (to - from) * Clamp01(t);
	}
	
	/// <summary>
	/// returns a random float between 0 (inclusive) and 1 (exclusive)
	/// </summary>
	/// <returns>The float.</returns>
	public static float NextFloat()
	{
		return (float)RNG.NextDouble();
	}
	
	/// <summary>
	/// returns a random float between 0 (inclusive) and max (exclusive)
	/// </summary>
	/// <returns>The float.</returns>
	/// <param name="max">Max.</param>
	public static float NextFloat(float max)
	{
		return (float)RNG.NextDouble() * max;
	}
	
	/// <summary>
	/// returns a random int between 0 (inclusive) and max (exclusive)
	/// </summary>
	/// <returns>The float.</returns>
	/// <param name="max">Max.</param>
	public static int NextInt(int max)
	{
		return RNG.Next(max);
	}


	/// <summary>
	/// returns a random float between 0 and 2 * PI
	/// </summary>
	/// <returns>The angle.</returns>
	public static float NextAngle()
	{
		return (float) RNG.NextDouble() * Mathf.TwoPi;
	}


	/// <summary>
	/// Returns a random unit vector with direction between 0 and 2 * PI
	/// </summary>
	/// <returns></returns>
	public static Vector2 NextUnitVector()
	{
		float angle = NextAngle();
		return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
	}


	// /// <summary>
	// /// returns a random color
	// /// </summary>
	// /// <returns>The color.</returns>
	// public static Color NextColor()
	// {
	// 	return new Color(NextFloat(), NextFloat(), NextFloat());
	// }


	/// <summary>
	/// Returns a random integer between min (inclusive) and max (exclusive)
	/// </summary>
	/// <param name="min"></param>
	/// <param name="max"></param>
	/// <returns></returns>
	public static int RandomRange(int min, int max)
	{
		return RNG.Next(min, max);
	}


	/// <summary>
	/// Returns a random float between min (inclusive) and max (exclusive)
	/// </summary>
	/// <param name="min"></param>
	/// <param name="max"></param>
	/// <returns></returns>
	public static float RandomRange(float min, float max)
	{
		return min + NextFloat(max - min);
	}


	/// <summary>
	/// Returns a random Vector2, and x- and y-values of which are between min (inclusive) and max (exclusive)
	/// </summary>
	/// <param name="min"></param>
	/// <param name="max"></param>
	/// <returns></returns>
	public static Vector2 RandomRange(Vector2 min, Vector2 max)
	{
		return min + new Vector2(NextFloat(max.X - min.X), NextFloat(max.Y - min.Y));
	}
	
	public static bool RandomBool () {
		return RNG.NextSingle() > 0.5f;
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float AngleBetweenVectors(Vector2 from, Vector2 to)
	{
		return Atan2(to.Y - from.Y, to.X - from.X);
	}


	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 AngleToVector(float angleRadians, float length)
	{
		return new Vector2(Cos(angleRadians) * length, Sin(angleRadians) * length);
	}
	
	/// <summary>
	/// Converts degrees to radians.
	/// </summary>
	/// <param name="degrees">The angle in degrees.</param>
	/// <returns>The angle in radians.</returns>
	/// <remarks>
	/// This method uses double precision internally, though it returns single float.
	/// Factor = pi / 180
	/// </remarks>
	public static float ToRadians(float degrees)
	{
		return (float)(degrees * 0.017453292519943295769236907684886);
	}
	
	public static float ToDegrees(float radians)
	{
		return (float) (radians * 57.295779513082320876798154814105);
	}
	
}
