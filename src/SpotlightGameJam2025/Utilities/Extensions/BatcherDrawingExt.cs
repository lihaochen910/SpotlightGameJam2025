using System.Numerics;
using Foster.Framework;
using Nez;
using Nez.Textures;
using Color = Foster.Framework.Color;


namespace SpotlightGameJam2025.Utilities;

/// <summary>
/// an assortment of helper methods to assist with drawing
/// </summary>
public static class BatcherDrawingExt
{
	private static RectInt _tempRect;
	
	#region Line

	public static void DrawLine(this Batcher batcher, Vector2 start, Vector2 end, Color color)
	{
		DrawLineAngle(batcher, start, Mathf.AngleBetweenVectors(start, end), Vector2.Distance(start, end), color);
	}


	public static void DrawLine(this Batcher batcher, Vector2 start, Vector2 end, Color color, float thickness)
	{
		DrawLineAngle(batcher, start, Mathf.AngleBetweenVectors(start, end), Vector2.Distance(start, end), color,
			thickness);
	}


	public static void DrawLine(this Batcher batcher, float x1, float y1, float x2, float y2, Color color)
	{
		DrawLine(batcher, new Vector2(x1, y1), new Vector2(x2, y2), color);
	}


	/// <summary>
	/// Draws a list of connected points
	/// </summary>
	/// <param name="points">The points to connect with lines</param>
	/// <param name="color">The color to use</param>
	/// <param name="thickness">The thickness of the lines</param>
	public static void DrawPoints(this Batcher batcher, List<Vector2> points, Color color, float thickness = 1)
	{
		if (points.Count < 2)
			return;

		batcher.SetIgnoreRoundingDestinations(true);
		for (int i = 1; i < points.Count; i++)
			DrawLine(batcher, points[i - 1], points[i], color, thickness);
		batcher.SetIgnoreRoundingDestinations(false);
	}


	/// <summary>
	/// Draws a list of connected points
	/// </summary>
	/// <param name="points">The points to connect with lines</param>
	/// <param name="color">The color to use</param>
	/// <param name="thickness">The thickness of the lines</param>
	public static void DrawPoints(this Batcher batcher, Vector2[] points, Color color, float thickness = 1)
	{
		if (points.Length < 2)
			return;

		batcher.SetIgnoreRoundingDestinations(true);
		for (int i = 1; i < points.Length; i++)
			DrawLine(batcher, points[i - 1], points[i], color, thickness);
		batcher.SetIgnoreRoundingDestinations(false);
	}


	/// <summary>
	/// Draws a list of connected points
	/// </summary>
	/// <param name="points">The points to connect with lines</param>
	/// <param name="color">The color to use</param>
	/// <param name="thickness">The thickness of the lines</param>
	/// <param name="closePoly">If set to <c>true</c> the first and last points will be connected.</param>
	public static void DrawPoints(this Batcher batcher, Vector2 position, Vector2[] points, Color color,
	                              bool closePoly = true, float thickness = 1)
	{
		if (points.Length < 2)
			return;

		batcher.SetIgnoreRoundingDestinations(true);
		for (int i = 1; i < points.Length; i++)
			DrawLine(batcher, position + points[i - 1], position + points[i], color, thickness);

		if (closePoly)
			DrawLine(batcher, position + points[points.Length - 1], position + points[0], color, thickness);
		batcher.SetIgnoreRoundingDestinations(false);
	}


	public static void DrawPolygon(this Batcher batcher, Vector2 position, Vector2[] points, Color color,
	                               bool closePoly = true, float thickness = 1)
	{
		if (points.Length < 2)
			return;

		batcher.SetIgnoreRoundingDestinations(true);
		for (int i = 1; i < points.Length; i++)
			DrawLine(batcher, position + points[i - 1], position + points[i], color, thickness);


		if (closePoly)
			DrawLine(batcher, position + points[points.Length - 1], position + points[0], color, thickness);
		batcher.SetIgnoreRoundingDestinations(false);
	}

	#endregion


	#region Line Angle

	public static void DrawLineAngle(this Batcher batcher, Vector2 start, float radians, float length, Color color)
	{
		// batcher.Sprite(Assets.PixelSprite, start, Assets.PixelSprite.SourceRect, color,
		// 	radians, Vector2.Zero, new Vector2(length, 1), SpriteEffects.None, 0);
		// batcher.Image(Assets.PixelTexture, start, Vector2.Zero, new Vector2(length, 1), radians, color);
		
		// // Foster Batcher doesn't have Sprite method, use Rect instead for pixel drawing
		batcher.PushMatrix( Transform.CreateMatrix( start, Vector2.Zero, new Vector2( length, 1 ), radians ) *
							batcher.Matrix );
		batcher.Rect(0, 0, length, 1, color);
		batcher.PopMatrix();
	}


	public static void DrawLineAngle(this Batcher batcher, Vector2 start, float radians, float length, Color color,
	                                 float thickness)
	{
		// batcher.Sprite(Assets.PixelSprite, start, Assets.PixelSprite.SourceRect, color,
		// 	radians, new Vector2(0f, 0.5f), new Vector2(length, thickness), SpriteEffects.None, 0);
		// batcher.Image(Assets.PixelTexture, start, new Vector2(0f, 0.5f), new Vector2(length, thickness), radians, color);
		
		// Calculate the offset to center the line vertically
		var offset = -thickness * 0.5f;
		batcher.PushMatrix( Transform.CreateMatrix( start, Vector2.Zero, new Vector2( length, thickness ), radians ) * batcher.Matrix );
		batcher.Rect(0, offset, length, thickness, color);
		batcher.PopMatrix();
	}


	public static void DrawLineAngle(this Batcher batcher, float startX, float startY, float radians, float length,
	                                 Color color)
	{
		DrawLineAngle(batcher, new Vector2(startX, startY), radians, length, color);
	}

	#endregion


	#region Circle

	public static void DrawCircle(this Batcher batcher, Vector2 position, float radius, Color color,
	                              float thickness = 1f, int resolution = 12)
	{
		var last = Vector2.UnitX * radius;
		var lastP = VectorExt.Perpendicular(last);

		batcher.SetIgnoreRoundingDestinations(true);
		for (int i = 1; i <= resolution; i++)
		{
			var at = Mathf.AngleToVector(i * Mathf.PiOver2 / resolution, radius);
			var atP = VectorExt.Perpendicular(at);

			DrawLine(batcher, position + last, position + at, color, thickness);
			DrawLine(batcher, position - last, position - at, color, thickness);
			DrawLine(batcher, position + lastP, position + atP, color, thickness);
			DrawLine(batcher, position - lastP, position - atP, color, thickness);

			last = at;
			lastP = atP;
		}

		batcher.SetIgnoreRoundingDestinations(false);
	}


	public static void DrawCircle(this Batcher batcher, float x, float y, float radius, Color color,
	                              int thickness = 1, int resolution = 12)
	{
		DrawCircle(batcher, new Vector2(x, y), radius, color, thickness, resolution);
	}

	#endregion


	#region Rect

	// public static void DrawRect(this Batcher batcher, float x, float y, float width, float height, Color color)
	// {
	// 	_tempRect.X = (int)x;
	// 	_tempRect.Y = (int)y;
	// 	_tempRect.Width = (int)width;
	// 	_tempRect.Height = (int)height;
	// 	// batcher.Sprite(Assets.PixelSprite, _tempRect, Assets.PixelSprite.SourceRect, color);
	// 	batcher.Sprite(Assets.PixelSprite, _tempRect, color);
	// }
	//
	//
	// public static void DrawRect(this Batcher batcher, Vector2 position, float width, float height, Color color)
	// {
	// 	DrawRect(batcher, position.X, position.Y, width, height, color);
	// }
	//
	//
	// public static void DrawRect(this Batcher batcher, RectInt rect, Color color)
	// {
	// 	// batcher.Sprite(Assets.PixelSprite, rect, Assets.PixelSprite.SourceRect, color);
	// 	batcher.Sprite(Assets.PixelSprite, rect, color);
	// }

	#endregion


	#region Hollow Rect

	public static void HollowRect(this Batcher batcher, float x, float y, float width, float height,
	                                  Color color, float thickness = 1)
	{
		// var tl = VectorExt.Round(new Vector2(x, y));
		// var tr = VectorExt.Round(new Vector2(x + width, y));
		// var br = VectorExt.Round(new Vector2(x + width, y + height));
		// var bl = VectorExt.Round(new Vector2(x, y + height));
		//
		// batcher.SetIgnoreRoundingDestinations(true);
		// batcher.DrawLine(tl, tr, color, thickness);
		// batcher.DrawLine(tr, br, color, thickness);
		// batcher.DrawLine(br, bl, color, thickness);
		// batcher.DrawLine(bl, tl, color, thickness);
		// batcher.SetIgnoreRoundingDestinations(false);
		
		// Draw hollow rect using 4 filled rectangles to avoid corner gaps
		// Top edge
		batcher.Rect(x, y, width, thickness, color);
		// Bottom edge
		batcher.Rect(x, y + height - thickness, width, thickness, color);
		// Left edge (excluding corners already drawn)
		batcher.Rect(x, y + thickness, thickness, height - thickness * 2, color);
		// Right edge (excluding corners already drawn)
		batcher.Rect(x + width - thickness, y + thickness, thickness, height - thickness * 2, color);
	}


	public static void HollowRect(this Batcher batcher, Vector2 position, float width, float height,
	                                  Color color, float thickness = 1)
	{
		HollowRect(batcher, position.X, position.Y, width, height, color, thickness);
	}


	public static void HollowRect(this Batcher batcher, RectInt rect, Color color, float thickness = 1)
	{
		HollowRect(batcher, rect.X, rect.Y, rect.Width, rect.Height, color, thickness);
	}


	public static void HollowRect(this Batcher batcher, RectangleF rect, Color color, float thickness = 1)
	{
		HollowRect(batcher, rect.X, rect.Y, rect.Width, rect.Height, color, thickness);
	}

	#endregion


	#region Pixel

	public static void DrawPixel(this Batcher batcher, float x, float y, Color color, int size = 1)
	{
		DrawPixel(batcher, new Vector2(x, y), color, size);
	}


	public static void DrawPixel(this Batcher batcher, Vector2 position, Color color, int size = 1)
	{
		var destRect = new RectInt((int)position.X, (int)position.Y, size, size);
        if (size != 1)
		{
            destRect.X -= (int)(size * 0.5f);
            destRect.Y -= (int)(size * 0.5f);
		}

        // batcher.Sprite(Assets.PixelSprite, destRect.Position, Assets.PixelSprite.SourceRect, color);
        batcher.Sprite(Assets.PixelSprite, destRect.Position, color);
	}

	#endregion


	#region Sprite

	/// <summary>
	/// 绘制精灵到指定位置
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="position">绘制位置</param>
	/// <param name="color">颜色</param>
	public static void Sprite(this Batcher batcher, Sprite sprite, Vector2 position, Color color)
	{
	    var subtexture = new Subtexture(sprite.Texture2D, 
	        new Rect(sprite.SourceRect.X, sprite.SourceRect.Y, sprite.SourceRect.Width, sprite.SourceRect.Height));
	    batcher.Image(subtexture, position, sprite.Origin, Vector2.One, 0f, color);
	}

	/// <summary>
	/// 绘制精灵到指定位置，带缩放
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="position">绘制位置</param>
	/// <param name="color">颜色</param>
	/// <param name="scale">缩放</param>
	public static void Sprite(this Batcher batcher, Sprite sprite, Vector2 position, Color color, float scale)
	{
	    var subtexture = new Subtexture(sprite.Texture2D, 
	        new Rect(sprite.SourceRect.X, sprite.SourceRect.Y, sprite.SourceRect.Width, sprite.SourceRect.Height));
	    batcher.Image(subtexture, position, sprite.Origin, new Vector2(scale), 0f, color);
	}

	/// <summary>
	/// 绘制精灵到指定位置，带旋转和缩放
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="position">绘制位置</param>
	/// <param name="color">颜色</param>
	/// <param name="rotation">旋转角度（弧度）</param>
	/// <param name="scale">缩放</param>
	public static void Sprite(this Batcher batcher, Sprite sprite, Vector2 position, Color color, float rotation, float scale)
	{
	    var subtexture = new Subtexture(sprite.Texture2D, 
	        new Rect(sprite.SourceRect.X, sprite.SourceRect.Y, sprite.SourceRect.Width, sprite.SourceRect.Height));
	    batcher.Image(subtexture, position, sprite.Origin, new Vector2(scale), rotation, color);
	}

	/// <summary>
	/// 绘制精灵到指定位置，带旋转、缩放和翻转
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="position">绘制位置</param>
	/// <param name="color">颜色</param>
	/// <param name="rotation">旋转角度（弧度）</param>
	/// <param name="scale">缩放</param>
	/// <param name="effects">翻转效果</param>
	public static void Sprite(this Batcher batcher, Sprite sprite, Vector2 position, Color color, float rotation, float scale, SpriteEffects effects)
	{
	    var subtexture = new Subtexture(sprite.Texture2D, 
	        new Rect(sprite.SourceRect.X, sprite.SourceRect.Y, sprite.SourceRect.Width, sprite.SourceRect.Height));
	    
	    var scaleX = effects.HasFlag(SpriteEffects.FlipHorizontally) ? -scale : scale;
	    var scaleY = effects.HasFlag(SpriteEffects.FlipVertically) ? -scale : scale;
	    
	    batcher.Image(subtexture, position, sprite.Origin, new Vector2(scaleX, scaleY), rotation, color);
	}

	/// <summary>
	/// 绘制精灵到指定位置，带旋转、缩放向量和翻转
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="position">绘制位置</param>
	/// <param name="color">颜色</param>
	/// <param name="rotation">旋转角度（弧度）</param>
	/// <param name="scale">缩放向量</param>
	/// <param name="effects">翻转效果</param>
	public static void Sprite(this Batcher batcher, Sprite sprite, Vector2 position, Color color, float rotation, Vector2 scale, SpriteEffects effects)
	{
	    var subtexture = new Subtexture(sprite.Texture2D, 
	        new Rect(sprite.SourceRect.X, sprite.SourceRect.Y, sprite.SourceRect.Width, sprite.SourceRect.Height));
	    
	    var scaleX = effects.HasFlag(SpriteEffects.FlipHorizontally) ? -scale.X : scale.X;
	    var scaleY = effects.HasFlag(SpriteEffects.FlipVertically) ? -scale.Y : scale.Y;
	    
	    batcher.Image(subtexture, position, sprite.Origin, new Vector2(scaleX, scaleY), rotation, color);
	}

	/// <summary>
	/// 绘制精灵到指定位置，带旋转、缩放、自定义原点和翻转
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="position">绘制位置</param>
	/// <param name="color">颜色</param>
	/// <param name="rotation">旋转角度（弧度）</param>
	/// <param name="origin">自定义原点</param>
	/// <param name="scale">缩放向量</param>
	/// <param name="effects">翻转效果</param>
	public static void Sprite(this Batcher batcher, Sprite sprite, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects)
	{
	    var subtexture = new Subtexture(sprite.Texture2D, 
	        new Rect(sprite.SourceRect.X, sprite.SourceRect.Y, sprite.SourceRect.Width, sprite.SourceRect.Height));
	    
	    var scaleX = effects.HasFlag(SpriteEffects.FlipHorizontally) ? -scale.X : scale.X;
	    var scaleY = effects.HasFlag(SpriteEffects.FlipVertically) ? -scale.Y : scale.Y;
	    
	    batcher.Image(subtexture, position, origin, new Vector2(scaleX, scaleY), rotation, color);
	}

	/// <summary>
	/// 绘制精灵到指定矩形区域
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="destinationRectangle">目标矩形</param>
	/// <param name="color">颜色</param>
	public static void Sprite(this Batcher batcher, Sprite sprite, RectInt destinationRectangle, Color color)
	{
	    var subtexture = new Subtexture(sprite.Texture2D, 
	        new Rect(sprite.SourceRect.X, sprite.SourceRect.Y, sprite.SourceRect.Width, sprite.SourceRect.Height));
	    
	    var rect = new Rect(destinationRectangle.X, destinationRectangle.Y, 
	        destinationRectangle.Width, destinationRectangle.Height);
	    
	    batcher.ImageStretch(subtexture, rect, color);
	}

	/// <summary>
	/// 绘制精灵到指定矩形区域，带旋转和翻转
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="destinationRectangle">目标矩形</param>
	/// <param name="color">颜色</param>
	/// <param name="rotation">旋转角度（弧度）</param>
	/// <param name="effects">翻转效果</param>
	public static void Sprite(this Batcher batcher, Sprite sprite, RectInt destinationRectangle, Color color, float rotation, SpriteEffects effects)
	{
	    var subtexture = new Subtexture(sprite.Texture2D, 
	        new Rect(sprite.SourceRect.X, sprite.SourceRect.Y, sprite.SourceRect.Width, sprite.SourceRect.Height));
	    
	    var rect = new Rect(destinationRectangle.X, destinationRectangle.Y, 
	        destinationRectangle.Width, destinationRectangle.Height);
	    
	    var scaleX = effects.HasFlag(SpriteEffects.FlipHorizontally) ? -1f : 1f;
	    var scaleY = effects.HasFlag(SpriteEffects.FlipVertically) ? -1f : 1f;
	    
	    batcher.ImageStretch(subtexture, rect, sprite.Origin, new Vector2(scaleX, scaleY), rotation, color);
	}

	/// <summary>
	/// 绘制精灵帧动画
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprites">精灵帧序列</param>
	/// <param name="frameIndex">当前帧索引</param>
	/// <param name="position">绘制位置</param>
	/// <param name="color">颜色</param>
	public static void DrawSpriteAnimation(this Batcher batcher, List<Sprite> sprites, int frameIndex, Vector2 position, Color color)
	{
	    if (sprites != null && sprites.Count > 0 && frameIndex >= 0 && frameIndex < sprites.Count)
	    {
	        Sprite(batcher, sprites[frameIndex], position, color);
	    }
	}

	/// <summary>
	/// 绘制精灵帧动画，带缩放和旋转
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprites">精灵帧序列</param>
	/// <param name="frameIndex">当前帧索引</param>
	/// <param name="position">绘制位置</param>
	/// <param name="color">颜色</param>
	/// <param name="rotation">旋转角度（弧度）</param>
	/// <param name="scale">缩放</param>
	/// <param name="effects">翻转效果</param>
	public static void SpriteAnimation(this Batcher batcher, List<Sprite> sprites, int frameIndex, Vector2 position, Color color, float rotation, float scale, SpriteEffects effects = SpriteEffects.None)
	{
	    if (sprites != null && sprites.Count > 0 && frameIndex >= 0 && frameIndex < sprites.Count)
	    {
	        Sprite(batcher, sprites[frameIndex], position, color, rotation, scale, effects);
	    }
	}

	/// <summary>
	/// 绘制九宫格精灵
	/// </summary>
	/// <param name="batcher">批处理器</param>
	/// <param name="sprite">要绘制的精灵</param>
	/// <param name="renderRect">渲染矩形</param>
	/// <param name="color">颜色</param>
	/// <param name="marginLeft">左边距</param>
	/// <param name="marginRight">右边距</param>
	/// <param name="marginTop">上边距</param>
	/// <param name="marginBottom">下边距</param>
	public static void NinePatchSprite(this Batcher batcher, Sprite sprite, RectInt renderRect, Color color, int marginLeft, int marginRight, int marginTop, int marginBottom)
	{
	    var destRects = new RectInt[9];
	    sprite.GenerateNinePatchRects(renderRect, destRects, marginLeft, marginRight, marginTop, marginBottom);

	    // 计算源矩形
	    var sourceRects = new RectInt[9];
	    sprite.GenerateNinePatchRects(sprite.SourceRect, sourceRects, marginLeft, marginRight, marginTop, marginBottom);

	    // 绘制九个部分
	    for (int i = 0; i < 9; i++)
	    {
	        var subtexture = new Subtexture(sprite.Texture2D, 
	            new Rect(sourceRects[i].X, sourceRects[i].Y, sourceRects[i].Width, sourceRects[i].Height));
	        
	        var rect = new Rect(destRects[i].X, destRects[i].Y, destRects[i].Width, destRects[i].Height);
	        batcher.ImageStretch(subtexture, rect, color);
	    }
	}

	#endregion
}