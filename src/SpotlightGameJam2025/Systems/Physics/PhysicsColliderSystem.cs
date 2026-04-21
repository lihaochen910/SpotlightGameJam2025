using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using CircleCollider = SpotlightGameJam2025.Components.CircleCollider;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public sealed class PhysicsColliderSystem : MoonTools.ECS.System, IDisposable {
	
	private readonly Filter _boxColliderFilter;
	private readonly Filter _boxColliderPendingDestroyFilter;
	private readonly Filter _circleColliderFilter;

	/// <summary>
	/// stores all the active trigger intersection pairs that occurred in the current frame
	/// </summary>
	private HashSet<Pair<Collider>> _activeTriggerIntersections = new HashSet<Pair<Collider>>();

	/// <summary>
	/// stores the previous frames trigger intersection pairs so that we can detect exits
	/// </summary>
	private HashSet<Pair<Collider>> _previousTriggerIntersections = new HashSet<Pair<Collider>>();
	
	/// <summary>
	/// stores all the active collision pairs that occurred in the current frame (non-trigger colliders)
	/// </summary>
	private HashSet<Pair<Collider>> _activeCollisionIntersections = new HashSet<Pair<Collider>>();

	/// <summary>
	/// stores the previous frames collision pairs so that we can detect exits
	/// </summary>
	private HashSet<Pair<Collider>> _previousCollisionIntersections = new HashSet<Pair<Collider>>();

	public PhysicsColliderSystem( World world ) : base( world ) {
		_boxColliderFilter = FilterBuilder
							 .Include< Transform >()
							 .Include< TransformMatrix >()
							 .Include< BoxCollider >()
							 .Exclude< PendingDestroy >()
							 .Build();
		
		_boxColliderPendingDestroyFilter = FilterBuilder
										   .Include< Transform >()
										   .Include< TransformMatrix >()
										   .Include< BoxCollider >()
										   .Include< PendingDestroy >()
										   .Build();
		
		_circleColliderFilter = FilterBuilder
								.Include< Transform >()
								.Include< TransformMatrix >()
								.Include< CircleCollider >()
								.Build();
	}
	
	public void Dispose() {
		_activeTriggerIntersections.Clear();
		_previousTriggerIntersections.Clear();
		_activeCollisionIntersections.Clear();
		_previousCollisionIntersections.Clear();
		Physics.RemoveAllCollider();
	}

	public override void Update( TimeSpan delta ) {
		// Step 1: Update all collider positions and rotations
		UpdateBoxColliders();
		UpdateCircleColliders();
		
		// Step 2: Detect all collisions and triggers
		DetectCollisions();
		
		// Step 3: Process collision exits and prepare for next frame
		ProcessExitEvents();
	}

	private void UpdateBoxColliders() {
		foreach ( var entity in _boxColliderFilter.Entities ) {
			var transform = Get< Transform >( entity );
			var transformMatrix = Get< TransformMatrix >( entity );
			var boxColliderComponent = Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id );
			boxCollider.Entity = entity;
			boxCollider.Position = transformMatrix.Value.Translation;
			boxCollider.Scale = transform.Scale;
			boxCollider.Rotation = transform.Rotation;
			
			if ( boxCollider._isPositionDirty || boxCollider._isRotationDirty ) {
				Physics.UpdateCollider( boxCollider );
			}
		}

		foreach ( var entity in _boxColliderPendingDestroyFilter.Entities ) {
			var boxColliderComponent = Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id );
			boxCollider.IsEnabled = false;
			
			UnrelateAll< CollisionWith >( entity );
			
			if ( HasOutRelation< CollisionStayWith >( entity ) ) {
				foreach ( var outRelation in OutRelations< CollisionStayWith >( entity ) ) {
					Relate( outRelation, entity, new CollisionExitWith( boxColliderComponent.Id, entity ) );
				}
			}
			UnrelateAll< CollisionStayWith >( entity );
		}
	}

	private void UpdateCircleColliders() {
		foreach ( var entity in _circleColliderFilter.Entities ) {
			var transform = Get< Transform >( entity );
			var transformMatrix = Get< TransformMatrix >( entity );
			var circleColliderComponent = Get< CircleCollider >( entity );
			var circleCollider = RefValueStorage< Nez.Collider >.GetValue( circleColliderComponent.Id );
			circleCollider.Entity = entity;
			circleCollider.Position = transformMatrix.Value.Translation;
			circleCollider.Scale = transform.Scale;
			circleCollider.Rotation = transform.Rotation;
			
			if ( circleCollider._isPositionDirty || circleCollider._isRotationDirty ) {
				Physics.UpdateCollider( circleCollider );
			}
		}
	}

	private void DetectCollisions() {
		// Clear active intersections for this frame
		_activeTriggerIntersections.Clear();
		_activeCollisionIntersections.Clear();
		
		// Check box colliders
		foreach ( var entity in _boxColliderFilter.Entities ) {
			var boxColliderComponent = Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id );
			CheckColliderOverlaps( boxCollider );
		}
		
		// Check circle colliders
		foreach ( var entity in _circleColliderFilter.Entities ) {
			var circleColliderComponent = Get< CircleCollider >( entity );
			var circleCollider = RefValueStorage< Nez.Collider >.GetValue( circleColliderComponent.Id );
			CheckColliderOverlaps( circleCollider );
		}
	}

	private void CheckColliderOverlaps( Collider collider ) {
		if ( !collider.IsEnabled || collider.Entity == null ) {
			return;
		}

		// Fetch anything that we might collide with at our current position
		var neighbors = Physics.BoxcastBroadphaseExcludingSelf( collider, collider.CollidesWithLayers );
		
		foreach ( var neighbor in neighbors ) {
			// Skip if neighbor doesn't have an entity
			if ( neighbor.Entity == null ) {
				continue;
			}

			// Create a normalized pair to avoid duplicate processing
			// Always put the collider with smaller hash code first
			var pair = CreateNormalizedPair( collider, neighbor );
			
			// Skip if we already processed this pair
			if ( _activeTriggerIntersections.Contains( pair ) || _activeCollisionIntersections.Contains( pair ) ) {
				continue;
			}

			if ( !collider.Overlaps( neighbor ) ) {
				continue;
			}

			// Handle trigger events: at least one of the colliders must be a trigger
			if ( collider.IsTrigger || neighbor.IsTrigger ) {
				var shouldReportTriggerEvent = !_previousTriggerIntersections.Contains( pair );
				if ( shouldReportTriggerEvent ) {
					NotifyTriggerListeners( pair, true );
				}
				_activeTriggerIntersections.Add( pair );
			}
			// Handle collision events: both colliders must be non-triggers
			else {
				var shouldReportCollisionEvent = !_previousCollisionIntersections.Contains( pair );
				if ( shouldReportCollisionEvent ) {
					NotifyCollisionListeners( pair, true );
				}
				_activeCollisionIntersections.Add( pair );
			}
		}
	}

	private Pair<Collider> CreateNormalizedPair( Collider a, Collider b ) {
		// Always put the collider with smaller hash code first to ensure consistent ordering
		if ( a.GetHashCode() <= b.GetHashCode() ) {
			return new Pair<Collider>( a, b );
		}
		else {
			return new Pair<Collider>( b, a );
		}
	}

	private void ProcessExitEvents() {
		// Handle trigger exits
		_previousTriggerIntersections.ExceptWith( _activeTriggerIntersections );
		foreach ( var pair in _previousTriggerIntersections ) {
			NotifyTriggerListeners( pair, false );
		}
		_previousTriggerIntersections.Clear();
		_previousTriggerIntersections.UnionWith( _activeTriggerIntersections );

		// Handle collision exits
		_previousCollisionIntersections.ExceptWith( _activeCollisionIntersections );
		foreach ( var pair in _previousCollisionIntersections ) {
			NotifyCollisionListeners( pair, false );
		}
		_previousCollisionIntersections.Clear();
		_previousCollisionIntersections.UnionWith( _activeCollisionIntersections );
	}

	private void NotifyTriggerListeners( Pair<Collider> collisionPair, bool isEntering ) {
		// call the onTriggerEnter method for any relevant components
		if ( isEntering ) {
			var triggerWith = new TriggerWith( RefValueStorage< Collider >.GetID( collisionPair.Second ),
				collisionPair.Second.Entity!.Value );
			var triggerStayWith = new TriggerStayWith( triggerWith.ColliderId, triggerWith.Entity );
			Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, triggerWith );
			Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, triggerStayWith );
		}
		else {
			var triggerWith = new TriggerExitWith( RefValueStorage< Collider >.GetID( collisionPair.Second ),
				collisionPair.Second.Entity!.Value );
			Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, triggerWith );
			Unrelate< TriggerStayWith >( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value );
		}
		
		// also call it for the collider we moved onto if it wasn't destroyed by the first
		if ( collisionPair.Second.Entity != null ) {
			if ( isEntering ) {
				var triggerWith = new TriggerWith( RefValueStorage< Collider >.GetID( collisionPair.First ),
					collisionPair.First.Entity!.Value );
				var triggerStayWith = new TriggerStayWith( triggerWith.ColliderId, triggerWith.Entity );
				Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, triggerWith );
				Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, triggerStayWith );
			}
			else {
				var triggerWith = new TriggerExitWith( RefValueStorage< Collider >.GetID( collisionPair.First ),
					collisionPair.First.Entity!.Value );
				Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, triggerWith );
				Unrelate< TriggerStayWith >( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value );
			}
		}
	}
	
	private void NotifyCollisionListeners( Pair<Collider> collisionPair, bool isEntering ) {
		// call the onCollisionEnter method for any relevant components
		if ( isEntering ) {
			var collisionWith = new CollisionWith( RefValueStorage< Collider >.GetID( collisionPair.Second ),
				collisionPair.Second.Entity!.Value );
			var collisionStayWith = new CollisionStayWith( collisionWith.ColliderId, collisionWith.Entity );
			Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, collisionWith );
			Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, collisionStayWith );
			
			// Log.Info( $"[PhysicsSystem] [{Time.FrameCount}] {collisionPair.First.Entity.Value.GetName(World)} Collision Enter -> {collisionPair.Second.Entity.Value.GetName(World)}" );
		}
		else {
			var collisionWith = new CollisionExitWith( RefValueStorage< Collider >.GetID( collisionPair.Second ),
				collisionPair.Second.Entity!.Value );
			Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, collisionWith );
			Unrelate< CollisionStayWith >( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value );
			
			// Log.Info( $"[PhysicsSystem] [{Time.FrameCount}] {collisionPair.First.Entity.Value.GetName(World)} Collision Exit -> {collisionPair.Second.Entity.Value.GetName(World)}" );
		}
		
		// also call it for the collider we moved onto if it wasn't destroyed by the first
		if ( collisionPair.Second.Entity != null && Has< ArcadeRigidbody >( collisionPair.Second.Entity.Value ) ) {
			if ( isEntering ) {
				var collisionWith = new CollisionWith( RefValueStorage< Collider >.GetID( collisionPair.First ),
					collisionPair.First.Entity!.Value );
				var collisionStayWith = new CollisionStayWith( collisionWith.ColliderId, collisionWith.Entity );
				Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, collisionWith );
				Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, collisionStayWith );
			}
			else {
				var collisionWith = new CollisionExitWith( RefValueStorage< Collider >.GetID( collisionPair.First ),
					collisionPair.First.Entity!.Value );
				Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, collisionWith );
				Unrelate< CollisionStayWith >( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value );
			}
		}
	}

	
}

/*
public sealed class PhysicsColliderSystem : MoonTools.ECS.System {
	
	private readonly Filter _boxColliderFilter;
	private readonly Filter _boxColliderWithoutHandleFilter;
	private readonly Filter _circleColliderFilter;

	public PhysicsColliderSystem( World world ) : base( world ) {
		_boxColliderFilter = FilterBuilder
							 .Include< Transform >()
							 .Include< TransformMatrix >()
							 .Include< BoxCollider >()
							 .Build();
		
		_boxColliderWithoutHandleFilter = FilterBuilder
										  .Include< Transform >()
										  .Include< TransformMatrix >()
										  .Include< BoxCollider >()
										  .Exclude< ColliderTriggerHelperHandle >()
										  .Build();
		
		_circleColliderFilter = FilterBuilder
								.Include< Transform >()
								.Include< TransformMatrix >()
								.Include< CircleCollider >()
								.Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _boxColliderWithoutHandleFilter.Entities ) {
			var colliderTriggerHelper = new ColliderTriggerHelper( entity, World );
			Set( entity, new ColliderTriggerHelperHandle( RefValueStorage< ColliderTriggerHelper >.GetID( colliderTriggerHelper ) ) );
		}

		foreach ( var entity in _boxColliderFilter.Entities ) {
			var transform = Get< Transform >( entity );
			var transformMatrix = Get< TransformMatrix >( entity );
			var boxColliderComponent = Get< BoxCollider >( entity );
			var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id );
			boxCollider.Entity = entity;
			boxCollider.Position = transformMatrix.Value.Translation;
			boxCollider.Scale = transform.Scale;
			boxCollider.Rotation = transform.Rotation;
			
			if ( boxCollider._isPositionDirty || boxCollider._isRotationDirty ) {
				Physics.UpdateCollider( boxCollider );
			}

			var cth = RefValueStorage< ColliderTriggerHelper >.GetValue( Get< ColliderTriggerHelperHandle >( entity ).Id );
			cth.Update();
		}
	}
	
}
*/

public sealed class PhysicsColliderPostFrameSystem : MoonTools.ECS.System {
	
	private readonly Filter _boxColliderFilter;
	private readonly Filter _circleColliderFilter;

	public PhysicsColliderPostFrameSystem( World world ) : base( world ) {
		_boxColliderFilter = FilterBuilder
							 .Include< Transform >()
							 .Include< TransformMatrix >()
							 .Include< BoxCollider >()
							 .Build();
		
		_circleColliderFilter = FilterBuilder
								.Include< Transform >()
								.Include< TransformMatrix >()
								.Include< CircleCollider >()
								.Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _boxColliderFilter.Entities ) {
			if ( HasInRelation< TriggerWith >( entity ) ) {
				UnrelateAll< TriggerWith >( entity );
			}
			if ( HasInRelation< TriggerExitWith >( entity ) ) {
				UnrelateAll< TriggerExitWith >( entity );
			}
			if ( HasInRelation< CollisionWith >( entity ) ) {
				UnrelateAll< CollisionWith >( entity );
			}
			if ( HasInRelation< CollisionExitWith >( entity ) ) {
				UnrelateAll< CollisionExitWith >( entity );
			}
		}
		
		foreach ( var entity in _circleColliderFilter.Entities ) {
			if ( HasInRelation< TriggerWith >( entity ) ) {
				UnrelateAll< TriggerWith >( entity );
			}
			if ( HasInRelation< TriggerExitWith >( entity ) ) {
				UnrelateAll< TriggerExitWith >( entity );
			}
			if ( HasInRelation< CollisionWith >( entity ) ) {
				UnrelateAll< CollisionWith >( entity );
			}
			if ( HasInRelation< CollisionExitWith >( entity ) ) {
				UnrelateAll< CollisionExitWith >( entity );
			}
		}
	}
	
}
