using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using Transform = Foster.Framework.Transform;


namespace SpotlightGameJam2025;

public class CircleDrawSystem : DrawSystem {

	private Filter _mainCameraFilter;
	private Filter _circleFilter;
	private Batcher _batcher;

	public CircleDrawSystem( World world, Batcher batcher ) : base( world ) {
		_mainCameraFilter = FilterBuilder
							.Include< Camera >()
							.Include< MainCamera >()
							.Include< Components.Transform >()
							.Build();

		_circleFilter = FilterBuilder
						.Include< CircleShape >()
						.Include< Components.Transform >()
						.Build();

		_batcher = batcher;
	}

	public override void Draw( TimeSpan deltaTime ) {
		if ( _mainCameraFilter.Empty ) {
			return;
		}
		
		if ( _circleFilter.Empty ) {
			return;
		}

		var mainCamera = _mainCameraFilter.NthEntity( 0 );
		// ref var cameraTransform = ref World.Get< Components.Transform >( mainCamera );
		// ref var cameraViewProjectionMatrix = ref World.Get< CameraViewProjectionMatrix >( mainCamera );
		ref var cameraTransformMatrix = ref World.Get< CameraTransformMatrix >( mainCamera );
		// _batcher.PushMatrix( 
		// 	-new Vector2( cameraTransform.Position.X, cameraTransform.Position.Y ),
		// 	new Vector2( cameraTransform.Scale.X, cameraTransform.Scale.Y ),
		// 	0f );
		_batcher.PushMatrix( cameraTransformMatrix.Value );
		 
		foreach ( var spriteEntity in _circleFilter.Entities ) {
			var transform = World.Get< Components.Transform >( spriteEntity );
			var circleShape = World.Get< CircleShape >( spriteEntity );
			
			_batcher.PushMatrix(new Vector2(transform.Position.X, transform.Position.Y));
				_batcher.PushMatrix(Matrix3x2.CreateScale(transform.Scale.X, transform.Scale.Y));
				_batcher.Circle( Vector2.Zero, circleShape.Radius, circleShape.Step, circleShape.Color );
				_batcher.PopMatrix();
			_batcher.PopMatrix();
		}

		_batcher.PopMatrix();

	}
	
}
