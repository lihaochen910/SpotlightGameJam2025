using System.Numerics;
using System.Text;
using Foster.Framework;
using SpotlightGameJam2025.Utilities;


namespace Nez.UI;

public static class SpriteFontExt {

	public static string WrapTextNez( this SpriteFont spriteFont, string text, float maxLineWidth ) {
		var words = text.Split( ' ' );
		var sb = new StringBuilder();
		var lineWidth = 0f;

		var spaceWidth = 0f;
		if ( spriteFont.Font.HasCharacter( ' ' ) ) {
			spaceWidth = spriteFont[ ' ' ].Subtexture.Width + spriteFont[ ' ' ].Advance;
		}

		if ( maxLineWidth < spaceWidth ) return string.Empty;

		foreach ( var word in words ) {
			var size = spriteFont.SizeOf( word );

			if ( lineWidth + size.X < maxLineWidth ) {
				sb.Append( word + " " );
				lineWidth += size.X + spaceWidth;
			}
			else {
				if ( size.X > maxLineWidth ) {
					if ( sb.ToString() == "" )
						sb.Append( WrapTextNez( spriteFont, word.Insert( word.Length / 2, " " ) + " ", maxLineWidth ) );
					else
						sb.Append( "\n" + WrapTextNez( spriteFont, word.Insert( word.Length / 2, " " ) + " ",
							maxLineWidth ) );
				}
				else {
					sb.Append( "\n" + word + " " );
					lineWidth = size.X + spaceWidth;
				}
			}
		}

		return sb.ToString();
	}
	
	/// <summary>
	/// truncates text and returns a new string with ellipsis appended if necessary. This method ignores all
	/// line breaks.
	/// </summary>
	/// <returns>The text.</returns>
	/// <param name="text">Text.</param>
	/// <param name="ellipsis">Ellipsis.</param>
	/// <param name="maxLineWidth">Max line width.</param>
	public static string TruncateText(this SpriteFont spriteFont, string text, string ellipsis, float maxLineWidth)
	{
		var spaceWidth = 0f;
		if ( spriteFont.Font.HasCharacter( ' ' ) ) {
			spaceWidth = spriteFont[ ' ' ].Subtexture.Width + spriteFont[ ' ' ].Advance;
		}
		
		if (maxLineWidth < spaceWidth)
			return string.Empty;

		var size = spriteFont.SizeOf(text);

		// do we even need to truncate?
		var ellipsisWidth = spriteFont.SizeOf(ellipsis).X;
		if (size.X > maxLineWidth)
		{
			var sb = new StringBuilder();

			var width = 0.0f;
			Font.Character? currentChar = null;
			Font.Character DefaultCharacter = spriteFont.Font.GetCharacter( ' ', 1f );
			var offsetX = 0.0f;
			var Spacing = Vector2.Zero;

			// determine how many chars we can fit in maxLineWidth - ellipsisWidth
			for (var i = 0; i < text.Length; i++)
			{
				var c = text[i];

				// we don't deal with line breaks or tabs
				if (c == '\r' || c == '\n')
					continue;

				if (currentChar != null)
					offsetX += Spacing.X + currentChar.Value.Advance;
				
				if (spriteFont.Font.HasCharacter(c))
					currentChar = spriteFont.Font.GetCharacter(c, 1f);
				else
					currentChar = DefaultCharacter;

				var proposedWidth = offsetX + currentChar.Value.Advance + Spacing.X;
				if (proposedWidth > width)
					width = proposedWidth;

				if (width < maxLineWidth - ellipsisWidth)
				{
					sb.Append(c);
				}
				else
				{
					// no more room. append our ellipsis and get out of here
					sb.Append(ellipsis);
					break;
				}
			}

			return sb.ToString();
		}

		return text;
	}


	public static SpriteFont.Character GetDefaultCharacter( this SpriteFont spriteFont ) {
		SpriteFont.Character character = default;
		if ( spriteFont.TryGetCharacter( ' ', out character ) ) {
			return character;
		}

		spriteFont.TryGetCharacter( 'a', out character );
		return character;
	}
	
}
