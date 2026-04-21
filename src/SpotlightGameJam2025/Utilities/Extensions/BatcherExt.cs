using System.Numerics;
using Foster.Framework;


namespace SpotlightGameJam2025.Utilities;

public static class BatcherExt {

	public static void DrawCoordinateSystem( this Batcher batcher, Vector2 origin, float arrowLength = 100f,
											 float arrowHeadSize = 10f ) {
		// // 绘制原点的蓝色方块
		// Color blueSquare = new Color( 0, 0, 255, 255 );
		// batcher.Rect( origin.X - 5, origin.Y - 5, 10, 10, blueSquare );

		// 绘制绿色Y轴箭头（向上）
		Color greenArrow = new Color( 0, 255, 0, 255 );

		// 绘制Y轴线
		batcher.Line( origin, new Vector2( origin.X, origin.Y - arrowLength ), 2f, greenArrow );

		// 绘制Y轴箭头
		Vector2 yArrowTip = new Vector2( origin.X, origin.Y - arrowLength );
		batcher.Triangle(
			yArrowTip,
			new Vector2( yArrowTip.X - arrowHeadSize / 2, yArrowTip.Y + arrowHeadSize ),
			new Vector2( yArrowTip.X + arrowHeadSize / 2, yArrowTip.Y + arrowHeadSize ),
			greenArrow
		);

		// 绘制红色X轴箭头（向右）
		Color redArrow = new Color( 255, 0, 0, 255 );

		// 绘制X轴线
		batcher.Line( origin, new Vector2( origin.X + arrowLength, origin.Y ), 2f, redArrow );

		// 绘制X轴箭头
		Vector2 xArrowTip = new Vector2( origin.X + arrowLength, origin.Y );
		batcher.Triangle(
			xArrowTip,
			new Vector2( xArrowTip.X - arrowHeadSize, xArrowTip.Y - arrowHeadSize / 2 ),
			new Vector2( xArrowTip.X - arrowHeadSize, xArrowTip.Y + arrowHeadSize / 2 ),
			redArrow
		);
	}

}
