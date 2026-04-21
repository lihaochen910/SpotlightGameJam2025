using Foster.Framework;


namespace SpotlightGameJam2025.Utilities;

// 扩展方法
public static class FontExtensions {

	public static bool HasCharacter( this Font font, char character ) {
		return font.GetGlyphIndex( character ) != 0;
	}

	public static bool ContainsCodepoint( this Font font, int codepoint ) {
		return font.GetGlyphIndex( codepoint ) != 0;
	}

}
