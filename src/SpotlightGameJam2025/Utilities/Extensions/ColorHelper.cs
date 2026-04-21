using System.Numerics;
using Foster.Framework;


namespace SpotlightGameJam2025.Utilities;

public static class ColorExt {

	/// <summary>
	/// Parses a string <paramref name="hex"/> to <see cref="Vector4"/>.
	/// </summary>
	/// <param name="hex">The string as the hex value, e.g. "#ff5545".</param>
	/// <returns>The converted color.</returns>
	public static Vector4 ToVector4Color( this string hex ) {
		if ( hex.StartsWith( "#" ) ) {
			hex = hex.Substring( 1, hex.Length - 1 );
		}
		
		int rgbInt = Convert.ToInt32( hex, 16 );
		byte r = ( byte )( ( rgbInt >> 16 ) & 255 );
		byte g = ( byte )( ( rgbInt >> 8 ) & 255 );
		byte b = ( byte )( rgbInt & 255 );        
		return new Vector4( r / 256f, g / 256f, b / 256f, 1 );
		// return new Vector4( r, g, b, 1 );
	}
	
	public static Color Create(Color color, int alpha)
	{
		var newColor = new Color();
		// newColor.PackedValue = 0;

		newColor.R = color.R;
		newColor.G = color.G;
		newColor.B = color.B;
		newColor.A = (byte)Math.Clamp(alpha, Byte.MinValue, Byte.MaxValue);
		return newColor;
	}
	
	public static Color Multiply(this Color self, Color second)
	{
		return new Color
		{
			R = (byte)(self.R * second.R / 255),
			G = (byte)(self.G * second.G / 255),
			B = (byte)(self.B * second.B / 255),
			A = (byte)(self.A * second.A / 255)
		};
	}

}
