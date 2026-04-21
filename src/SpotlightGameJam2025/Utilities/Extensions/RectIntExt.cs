using System.Numerics;
using Foster.Framework;


namespace SpotlightGameJam2025.Utilities;

public static class RectIntExt {
	
	/// <summary>
	/// calculates the union of the two Rectangles. The result will be a rectangle that encompasses the other two.
	/// </summary>
	public static void Union(ref RectInt value1, ref RectInt value2, out RectInt result)
	{
		result.X = Math.Min(value1.X, value2.X);
		result.Y = Math.Min(value1.Y, value2.Y);
		result.Width = Math.Max(value1.Right, value2.Right) - result.X;
		result.Height = Math.Max(value1.Bottom, value2.Bottom) - result.Y;
	}

	/// <summary>
	/// Update first to be the union of first and point
	/// </summary>
	/// <param name="first">First.</param>
	/// <param name="point">Point.</param>
	/// <param name="result">Result.</param>
	public static void Union(ref RectInt first, ref Point2 point, out RectInt result)
	{
		var rect = new RectInt(point.X, point.Y, 0, 0);
		Union(ref first, ref rect, out result);
	}
	
	/// <summary>
	/// gets the center point of the rectangle as a Vector2
	/// </summary>
	/// <returns>The center.</returns>
	/// <param name="rect">Rect.</param>
	public static Vector2 GetCenter(this RectInt rect) => new Vector2(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);

	/// <summary>
	/// gets the half size of the rect
	/// </summary>
	/// <returns>The half size.</returns>
	/// <param name="rect">Rect.</param>
	public static Vector2 GetHalfSize(this RectInt rect) => new Vector2(rect.Width * 0.5f, rect.Height * 0.5f);
	
	/// <summary>
	/// returns a rectangle from the passed in floats
	/// </summary>
	/// <returns>The floats.</returns>
	/// <param name="x">The x coordinate.</param>
	/// <param name="y">The y coordinate.</param>
	/// <param name="width">Width.</param>
	/// <param name="height">Height.</param>
	public static RectInt FromFloats(float x, float y, float width, float height)
	{
		return new RectInt((int) x, (int) y, (int) width, (int) height);
	}
	
}
