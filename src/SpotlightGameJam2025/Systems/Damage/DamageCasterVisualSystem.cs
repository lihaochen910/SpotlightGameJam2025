using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

public class DamageCasterVisualSystem : DrawSystem {

	private readonly Filter _mainCameraFilter;
	private readonly Filter _damageFilter;
	private readonly Batcher _batcher;

	public DamageCasterVisualSystem( World world, Batcher batcher ) : base( world ) {
		_mainCameraFilter = FilterBuilder
							.Include< Camera >()
							.Include< MainCamera >()
							.Include< CameraTransformMatrix >()
							.Build();

		_damageFilter = FilterBuilder
							 .Include< DamageCaster >()
							 .Include< DamageCasterVisual >()
							 .Include< TransformMatrix >()
							 .Include< BoxCollider >()
							 .Build();
		
		_batcher = batcher;
	}

	public override void Draw( TimeSpan deltaTime ) {
		var mainCamera = _mainCameraFilter.NthEntity( 0 );
		if ( !Has< CameraTransformMatrix >( mainCamera ) ) {
			return;
		}
		
		ref var cameraTransformMatrix = ref Get< CameraTransformMatrix >( mainCamera );
		_batcher.PushMatrix( cameraTransformMatrix.Value );
		
		foreach ( var entity in _damageFilter.Entities ) {
			var damageCaster = World.Get< DamageCaster >( entity );
			var damageCasterVisual = World.Get< DamageCasterVisual >( entity );
			var boxColliderComponent = World.Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
			if ( !damageCaster.Enabled ) {
				continue;
			}

			var bounds = boxCollider.Bounds;
			_batcher.RectLine(
				new Rect( new Vector2( bounds.X, bounds.Y ), bounds.Width, bounds.Height ),
				lineWeight: 0.4f,
				damageCasterVisual.Color );

		}

		_batcher.PopMatrix();
	}

}
