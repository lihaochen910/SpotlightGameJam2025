using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using CircleCollider = SpotlightGameJam2025.Components.CircleCollider;


namespace SpotlightGameJam2025;

public class DebugPhysicsColliderDrawSystem : DrawSystem {

	private Filter _mainCameraFilter;
	private Filter _boxColliderFilter;
	private Filter _circleColliderFilter;
	private Batcher _batcher;

	public DebugPhysicsColliderDrawSystem( World world, Batcher batcher ) : base( world ) {
		_mainCameraFilter = FilterBuilder
							.Include< Camera >()
							.Include< MainCamera >()
							.Include< CameraTransformMatrix >()
							.Build();
		
		_boxColliderFilter = FilterBuilder
							.Include< TransformMatrix >()
							.Include< BoxCollider >()
							.Build();

		_circleColliderFilter = FilterBuilder
								.Include< TransformMatrix >()
								.Include< CircleCollider >()
								.Build();

		_batcher = batcher;
	}

	public override void Draw( TimeSpan deltaTime ) {
		if ( !Physics.Debug ) {
			return;
		}
		
		if ( _mainCameraFilter.Empty ) {
			return;
		}
		
		var mainCamera = _mainCameraFilter.NthEntity( 0 );
		ref var cameraTransformMatrix = ref World.Get< CameraTransformMatrix >( mainCamera );
		_batcher.PushMatrix( cameraTransformMatrix.Value );
		
		foreach ( var entity in _boxColliderFilter.Entities ) {
			ref var transformMatrix = ref World.Get< TransformMatrix >( entity );
			var boxColliderComponent = World.Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
			if ( !boxCollider.IsEnabled ) {
				continue;
			}

			var bounds = boxCollider.Bounds;
			_batcher.RectLine( new Rect( new Vector2( bounds.X, bounds.Y ), bounds.Width, bounds.Height ), lineWeight: 0.4f, boxCollider.IsTrigger ? Color.Green : new Color( 254, 153, 0, 255 ) );
			
			_batcher.PushMatrix( transformMatrix.Value );
			
			_batcher.PushMatrix( Matrix3x2.CreateScale( 0.2f ) );
			_batcher.PushSampler( new TextureSampler( TextureFilter.Linear, TextureWrap.Clamp ) );
			// _batcher.Text( Assets.Font, $"collider #{boxCollider.GetHashCode()}", Vector2.Zero, Color.White );
			var line = 0f;

			Vector2 NextLine() {
				line += 20f;
				return new Vector2( 0, line );
			}
			
			if ( World.HasInRelation< TriggerStayWith >( entity ) ) {
				foreach ( var inRelationEntity in World.InRelations< TriggerStayWith >( entity ) ) {
					var triggerWith = World.GetRelationData< TriggerStayWith >( entity, inRelationEntity );
					var triggerWithCollider = RefValueStorage< Nez.Collider >.GetValue( triggerWith.ColliderId );
					_batcher.Text( Assets.PixelFont, $"  trigger in: #{triggerWithCollider.GetHashCode()}", NextLine(), Color.Cyan );
				}
			}
			
			if ( World.HasOutRelation< TriggerStayWith >( entity ) ) {
				foreach ( var outRelationEntity in World.OutRelations< TriggerStayWith >( entity ) ) {
					var triggerWith = World.GetRelationData< TriggerStayWith >( entity, outRelationEntity );
					var triggerWithCollider = RefValueStorage< Nez.Collider >.GetValue( triggerWith.ColliderId );
					_batcher.Text( Assets.PixelFont, $"  trigger out: #{triggerWithCollider.GetHashCode()}", NextLine(), Color.Cyan );
				}
			}
			
			_batcher.PopSampler();
			_batcher.PopMatrix();
			
			_batcher.PopMatrix();
		}

		_batcher.PopMatrix();
	}

}


public sealed class DebugCollisionSystem : MoonTools.ECS.System {

	private readonly Filter _filter;

	public DebugCollisionSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< DebugCollisionLogger >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			if ( World.HasInRelation< CollisionWith >( entity ) ) {
				foreach ( var inRelation in World.InRelations<CollisionWith>( entity ) ) {
					Log.Info( $"[{Time.FrameCount}] {entity.GetName(World)} Collision Enter -> {inRelation.GetName( World )}" );
				}
			}

			if ( World.HasInRelation< CollisionExitWith >( entity ) ) {
				foreach ( var inRelation in World.InRelations<CollisionExitWith>( entity ) ) {
					Log.Info( $"[{Time.FrameCount}] {entity.GetName(World)} Collision Exit -> {inRelation.GetName( World )}" );
				}
			}
			
		}
	}
	
}
