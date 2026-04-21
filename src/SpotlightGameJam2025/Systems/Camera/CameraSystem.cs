using System.Numerics;
using System.Runtime.CompilerServices;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using Transform = SpotlightGameJam2025.Components.Transform;
using VectorExt = SpotlightGameJam2025.Utilities.VectorExt;


namespace SpotlightGameJam2025;

[DoNotPause]
public class CameraSystem : MoonTools.ECS.System {

	private Filter _cameraFilter;
	private Game _game;

	public CameraSystem( World world, IServiceRegistry serviceRegistry ) : base( world ) {
		_cameraFilter = FilterBuilder.Include< Transform >().Include< Camera >().Build();
		_game = serviceRegistry.GetService< Game >();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var camera in _cameraFilter.Entities ) {
			ref var transform = ref Get< Transform >( camera );
			ref var transformMatrix = ref Get< TransformMatrix >( camera );
			// ref var cameraViewport = ref Get< CameraViewport >( camera );
			// var projectionMatrix =
			// 	Matrix4x4.CreateOrthographicOffCenter(
			// 		left: 0, right: cameraViewport.Size.X, bottom: 0,
			// 		top: cameraViewport.Size.Y, zFarPlane: -1, zNearPlane: 0 );
			// Set( camera, new CameraProjectionMatrix( projectionMatrix ) );
			
			var rotation = transform.Rotation;

			var cameraTransformMatrix =
				Matrix3x2.CreateTranslation( -transformMatrix.Value.Translation ) *
				Matrix3x2.CreateScale( new Vector2( transform.Scale.X ) ) *
				Matrix3x2.CreateRotation( rotation );
				// Matrix3x2.CreateScale( new Vector2( 1, -1 ) ) *
				// Matrix3x2.CreateTranslation( new Vector2( 0, cameraViewport.Size.Y ) ) *
				// Matrix3x2.CreateTranslation( new Vector2( cameraViewport.Size.X / 2f, cameraViewport.Size.Y / 2f ) );
				// Matrix3x2.CreateTranslation( Vector2.Zero );
			Set( camera, new CameraTransformMatrix( cameraTransformMatrix ) );
			
			Matrix3x2.Invert( cameraTransformMatrix, out var inverseCameraTransformMatrix );
			Set( camera, new CameraInverseTransformMatrix( inverseCameraTransformMatrix ) );

			// if ( Has< TransformMatrix >( camera ) ) {
			// 	ref var transformMatrix = ref Get< TransformMatrix >( camera );
			// 	var viewProjectionMatrix = transformMatrix.Value * projectionMatrix;
			// 	Set( camera, new CameraViewProjectionMatrix( viewProjectionMatrix ) );
			// }
			
			var bounds = default( RectangleF );
			var inset = default( CameraInset );

			if ( Has< CameraInset >( camera ) ) {
				inset = Get< CameraInset >( camera );
			}
			
			// top-left and bottom-right are needed by either rotated or non-rotated bounds
			var topLeft = ScreenToWorldPoint(new Vector2(_game.Screen.Bounds.Width + inset.Left,
				_game.Screen.Bounds.Y + inset.Top), ref inverseCameraTransformMatrix);
			var bottomRight = ScreenToWorldPoint(new Vector2(
				_game.Screen.Bounds.X + _game.Screen.Bounds.Width - inset.Right,
				_game.Screen.Bounds.Y + _game.Screen.Bounds.Height - inset.Bottom), ref inverseCameraTransformMatrix);

			if (rotation != 0)
			{
				// special care for rotated bounds. we need to find our absolute min/max values and create the bounds from that
				var topRight = ScreenToWorldPoint(new Vector2(
					_game.Screen.Bounds.X + _game.Screen.Bounds.Width - inset.Right,
					_game.Screen.Bounds.Y + inset.Top), ref inverseCameraTransformMatrix);
				var bottomLeft = ScreenToWorldPoint(new Vector2(_game.Screen.Bounds.X + inset.Left,
					_game.Screen.Bounds.Y + _game.Screen.Bounds.Height - inset.Bottom), ref inverseCameraTransformMatrix);

				var minX = Mathf.MinOf(topLeft.X, bottomRight.X, topRight.X, bottomLeft.X);
				var maxX = Mathf.MaxOf(topLeft.X, bottomRight.X, topRight.X, bottomLeft.X);
				var minY = Mathf.MinOf(topLeft.Y, bottomRight.Y, topRight.Y, bottomLeft.Y);
				var maxY = Mathf.MaxOf(topLeft.Y, bottomRight.Y, topRight.Y, bottomLeft.Y);

				bounds.Location = new Vector2(minX, minY);
				bounds.Width = maxX - minX;
				bounds.Height = maxY - minY;
			}
			else
			{
				bounds.Location = topLeft;
				bounds.Width = bottomRight.X - topLeft.X;
				bounds.Height = bottomRight.Y - topLeft.Y;
			}

			Set( camera, new CameraBounds( bounds ) );
		}
	}
	
	/// <summary>
	/// converts a point from screen coordinates to world
	/// </summary>
	/// <returns>The to world point.</returns>
	/// <param name="screenPosition">Screen position.</param>
	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static Vector2 ScreenToWorldPoint(Vector2 screenPosition, ref Matrix3x2 inverseTransformMatrix)
	{
		VectorExt.Transform(ref screenPosition, ref inverseTransformMatrix, out screenPosition);
		return screenPosition;
	}
	
	/// <summary>
	/// converts a point from world coordinates to screen
	/// </summary>
	/// <returns>The to screen point.</returns>
	/// <param name="worldPosition">World position.</param>
	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static Vector2 WorldToScreenPoint(Vector2 worldPosition, ref Matrix3x2 transformMatrix)
	{
		VectorExt.Transform(ref worldPosition, ref transformMatrix, out worldPosition);
		return worldPosition;
	}
	
}
