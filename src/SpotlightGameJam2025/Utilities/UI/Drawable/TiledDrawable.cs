using System.Numerics;
using Foster.Framework;
using Nez.Textures;
using SpotlightGameJam2025.Utilities;


namespace Nez.UI
{
	/// <summary>
	/// Draws a {@link Sprite} repeatedly to fill the area, instead of stretching it
	/// </summary>
	public class TiledDrawable : SpriteDrawable
	{
		public TiledDrawable(Sprite sprite) : base(sprite)
		{ }


		public TiledDrawable(Texture texture) : base(new Sprite(texture))
		{ }


		public override void Draw(Batcher batcher, float x, float y, float width, float height, Color color)
		{
			float regionWidth = Sprite.SourceRect.Width, regionHeight = Sprite.SourceRect.Height;
			int fullX = (int) (width / regionWidth), fullY = (int) (height / regionHeight);
			float remainingX = width - regionWidth * fullX, remainingY = height - regionHeight * fullY;
			float startX = x, startY = y;

			// draw all full, unclipped first
			for (var i = 0; i < fullX; i++)
			{
				y = startY;
				for (var j = 0; j < fullY; j++)
				{
					batcher.Image(Sprite, Sprite.SourceRect, new Vector2(x, y), Sprite.Origin, Vector2.One, 0f, color);
					y += regionHeight;
				}

				x += regionWidth;
			}

			var tempSourceRect = Sprite.SourceRect;
			if (remainingX > 0)
			{
				// right edge
				tempSourceRect.Width = (int) remainingX;
				y = startY;
				for (var ii = 0; ii < fullY; ii++)
				{
					batcher.Image(Sprite, tempSourceRect, new Vector2(x, y), Sprite.Origin, Vector2.One, 0f, color);
					y += regionHeight;
				}

				// lower right corner.
				tempSourceRect.Height = (int) remainingY;
				if (remainingY > 0)
					batcher.Image(Sprite, tempSourceRect, new Vector2(x, y), Sprite.Origin, Vector2.One, 0f, color);
			}

			tempSourceRect.Width = Sprite.SourceRect.Width;
			if (remainingY > 0)
			{
				// bottom edge
				tempSourceRect.Height = (int) remainingY;
				x = startX;
				for (var i = 0; i < fullX; i++)
				{
					batcher.Image(Sprite, tempSourceRect, new Vector2(x, y), Sprite.Origin, Vector2.One, 0f, color);
					x += regionWidth;
				}
			}
		}
	}
}