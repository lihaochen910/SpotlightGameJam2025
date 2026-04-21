using System.Numerics;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;


namespace SpotlightGameJam2025;

public sealed class MovingPlatformSystem : MoonTools.ECS.System {

	private readonly Filter _filter;
	private HashSet< Collider > _colliders;

	public MovingPlatformSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< Platform >()
				  .Include< PlatformController >()
				  .Include< ArcadeRigidbody >()
				  .Include< MovingPlatform >()
				  .Include< BoxCollider >()
				  .Build();

		_colliders = new HashSet< Collider >();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			// ref var platform = ref Get< Platform >( entity );
			ref var movingPlatform = ref Get< MovingPlatform >( entity );
			// ref var arcadeRigidbody = ref Get< ArcadeRigidbody >( entity );
			ref var arcadeRigidbodyState = ref Get< ArcadeRigidbodyState >( entity );
			var boxColliderComponent = Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;

			var motion = arcadeRigidbodyState.Motion;
			motion.Y = movingPlatform.DetectY;
			var bounds = boxCollider.Bounds;
			bounds.Location += motion;
			
			bool moved = false;
			
			// fetch anything that we might collide with at our new position
			var neighbors = Physics.BoxcastBroadphase( bounds, boxCollider.CollidesWithLayers );
			
			_colliders.Clear();
			foreach ( var neighbor in neighbors ) {
				if ( neighbor.Entity != null ) {
					_colliders.Add( neighbor );
				}
			}
			
			// MoveSolidX
			foreach ( var neighbor in _colliders ) {
				float amountX = motion.X;
				float pushAmountX;
				if ( amountX > 0 )
					pushAmountX = boxCollider.Bounds.Right - neighbor.Bounds.Left;
				else
					pushAmountX = boxCollider.Bounds.Left - neighbor.Bounds.Right;
				
				if ( Has< Mover >( neighbor.Entity.Value ) &&
					 Has< MoverState >( neighbor.Entity.Value ) ) {
					moved = true;
					ref var neighborTransform = ref Get< Transform >( neighbor.Entity.Value );
					ref var neighborMoverState = ref Get< MoverState >( neighbor.Entity.Value );
					var neighborBoxColliderComponent = Get< BoxCollider >( neighbor.Entity.Value );
					var neighborBoxCollider = RefValueStorage< Nez.Collider >.GetValue( neighborBoxColliderComponent.Id ) as Nez.BoxCollider;
					MoverSystem.Move( new Vector2( amountX, 0f ), ref neighborTransform, neighborBoxCollider,
						ref neighborMoverState, out var collisionResult );
				}
				else {
					if ( Has< Transform >( neighbor.Entity.Value ) ) {
						ref var neighborTransform = ref Get< Transform >( neighbor.Entity.Value );
						neighborTransform.Position += new Vector2( pushAmountX, 0 );
					}
				}
			}

			if ( !moved ) {
				foreach ( var neighbor in _colliders ) {
					if ( Has< Transform >( neighbor.Entity.Value ) ) {
						ref var neighborTransform = ref Get< Transform >( neighbor.Entity.Value );
						neighborTransform.Position += new Vector2( motion.X, 0 );
					}
				}
			}

			moved = false;
			
			// MoveSolidY
			foreach ( var neighbor in _colliders ) {
				float amountY = motion.Y;
				float pushAmountY;
				if (amountY > 0)
					pushAmountY = boxCollider.Bounds.Bottom - neighbor.Bounds.Top;
				else
					pushAmountY = boxCollider.Bounds.Top - neighbor.Bounds.Bottom;
				
				if ( Has< Mover >( neighbor.Entity.Value ) &&
					 Has< MoverState >( neighbor.Entity.Value ) ) {
					moved = true;
					ref var neighborTransform = ref Get< Transform >( neighbor.Entity.Value );
					ref var neighborMoverState = ref Get< MoverState >( neighbor.Entity.Value );
					var neighborBoxColliderComponent = Get< BoxCollider >( neighbor.Entity.Value );
					var neighborBoxCollider = RefValueStorage< Nez.Collider >.GetValue( neighborBoxColliderComponent.Id ) as Nez.BoxCollider;
					
					MoverSystem.Move( new Vector2( 0f, pushAmountY ), ref neighborTransform, neighborBoxCollider,
						ref neighborMoverState, out var collisionResult );
				}
				else {
					if ( Has< Transform >( neighbor.Entity.Value ) ) {
						ref var neighborTransform = ref Get< Transform >( neighbor.Entity.Value );
						neighborTransform.Position += new Vector2( 0f, pushAmountY );
					}
				}
			}
			
			if ( !moved ) {
				foreach ( var neighbor in _colliders ) {
					if ( Has< Transform >( neighbor.Entity.Value ) ) {
						ref var neighborTransform = ref Get< Transform >( neighbor.Entity.Value );
						neighborTransform.Position += new Vector2( motion.X, 0 );
					}
				}
			}
			
		}
	}


	public static void GetAllRidingActors( Entity platform, World world, ref List< Entity > list ) {
		ref var arcadeRigidbodyState = ref world.Get< ArcadeRigidbodyState >( platform );
		var boxCollider = RefValueStorage< Nez.Collider >.GetValue( world.Get< BoxCollider >( platform ).Id ) as Nez.BoxCollider;

		var motion = arcadeRigidbodyState.Motion;
		var bounds = boxCollider.Bounds;
		bounds.Location += motion;
		
		// fetch anything that we might collide with at our new position
		var neighbors = Physics.BoxcastBroadphase( bounds, boxCollider.CollidesWithLayers );
		foreach ( var neighbor in neighbors ) {
			if ( neighbor.Entity != null ) {
				list.Add( neighbor.Entity.Value );
			}
		}
	}
	
}
