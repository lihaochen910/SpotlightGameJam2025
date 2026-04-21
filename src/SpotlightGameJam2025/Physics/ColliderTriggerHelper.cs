using System.Collections.Generic;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using Time = SpotlightGameJam2025.Time;


namespace Nez
{
	/// <summary>
	/// helper class used by the Movers to manage trigger colliders interactions and calling ITriggerListeners.
	/// Also manages collision interactions for non-trigger colliders.
	/// </summary>
	public class ColliderTriggerHelper
	{
		private Entity _entity;
		private World _world;

		/// <summary>
		/// stores all the active intersection pairs that occured in the current frame
		/// </summary>
		HashSet<Pair<Collider>> _activeTriggerIntersections = new HashSet<Pair<Collider>>();

		/// <summary>
		/// stores the previous frames intersection pairs so that we can detect exits after moving this frame
		/// </summary>
		HashSet<Pair<Collider>> _previousTriggerIntersections = new HashSet<Pair<Collider>>();
		
		/// <summary>
		/// stores all the active collision pairs that occured in the current frame (non-trigger colliders)
		/// </summary>
		HashSet<Pair<Collider>> _activeCollisionIntersections = new HashSet<Pair<Collider>>();

		/// <summary>
		/// stores the previous frames collision pairs so that we can detect exits after moving this frame
		/// </summary>
		HashSet<Pair<Collider>> _previousCollisionIntersections = new HashSet<Pair<Collider>>();
		
		public ColliderTriggerHelper(Entity entity, World world)
		{
			_entity = entity;
			_world = world;
		}


		/// <summary>
		/// update should be called AFTER Entity is moved. It will take care of any ITriggerListeners that the Collider overlaps.
		/// </summary>
		public void Update()
		{
			// 3. do an overlap check of all entity.colliders that are triggers with all broadphase colliders, triggers or not.
			//    Any overlaps result in trigger events.
			void TickCollider( Collider collider ) {
				if ( !collider.IsEnabled ) {
					return;
				}

				// fetch anything that we might collide with us at our new position
				// var neighbors = Physics.BoxcastBroadphase(collider.Bounds, collider.CollidesWithLayers);
				var neighbors = Physics.BoxcastBroadphaseExcludingSelf(collider, collider.CollidesWithLayers);
				foreach (var neighbor in neighbors)
				{
					// Handle trigger events: at least one of the colliders must be a trigger
					if (collider.IsTrigger || neighbor.IsTrigger)
					{
						if (collider.Overlaps(neighbor))
						{
							var pair = new Pair<Collider>(collider, neighbor);

							// if we already have this pair in one of our sets (the previous or current trigger intersections) dont call the enter event
							var shouldReportTriggerEvent = !_activeTriggerIntersections.Contains(pair) &&
														   !_previousTriggerIntersections.Contains(pair);
							if (shouldReportTriggerEvent)
								NotifyTriggerListeners(pair, true);

							_activeTriggerIntersections.Add(pair);
						}
					}
					// Handle collision events: both colliders must be non-triggers
					else if (!collider.IsTrigger && !neighbor.IsTrigger)
					{
						if (collider.Overlaps(neighbor))
						{
							var pair = new Pair<Collider>(collider, neighbor);

							// if we already have this pair in one of our sets (the previous or current collision intersections) dont call the enter event
							var shouldReportCollisionEvent = !_activeCollisionIntersections.Contains(pair) &&
														     !_previousCollisionIntersections.Contains(pair);
							if (shouldReportCollisionEvent)
								NotifyCollisionListeners(pair, true);

							_activeCollisionIntersections.Add(pair);
						}
					}
				} // end foreach
			}

			if ( _world.Has< SpotlightGameJam2025.Components.BoxCollider >( _entity ) ) {
				var boxColliderComponent = _world.Get< SpotlightGameJam2025.Components.BoxCollider >( _entity );
				var boxCollider = RefValueStorage< Collider >.GetValue( boxColliderComponent.Id );
				TickCollider( boxCollider );
			}
			
			if ( _world.Has< SpotlightGameJam2025.Components.CircleCollider >( _entity ) ) {
				var circleColliderComponent = _world.Get< SpotlightGameJam2025.Components.CircleCollider >( _entity );
				var circleCollider = RefValueStorage< Collider >.GetValue( circleColliderComponent.Id );
				TickCollider( circleCollider );
			}
			
			CheckForExitedColliders();
		}
		
		void CheckForExitedColliders()
		{
			// Handle trigger exits
			// remove all the triggers that we did interact with this frame leaving us with the ones we exited
			_previousTriggerIntersections.ExceptWith(_activeTriggerIntersections);

			foreach (var pair in _previousTriggerIntersections)
				NotifyTriggerListeners(pair, false);

			// clear out the previous set cause we are done with it for now
			_previousTriggerIntersections.Clear();

			// add in all the currently active triggers
			_previousTriggerIntersections.UnionWith(_activeTriggerIntersections);

			// clear out the active set in preparation for the next frame
			_activeTriggerIntersections.Clear();

			// Handle collision exits
			// remove all the collisions that we did interact with this frame leaving us with the ones we exited
			_previousCollisionIntersections.ExceptWith(_activeCollisionIntersections);

			foreach (var pair in _previousCollisionIntersections)
				NotifyCollisionListeners(pair, false);

			// clear out the previous set cause we are done with it for now
			_previousCollisionIntersections.Clear();

			// add in all the currently active collisions
			_previousCollisionIntersections.UnionWith(_activeCollisionIntersections);

			// clear out the active set in preparation for the next frame
			_activeCollisionIntersections.Clear();
		}
		
		void NotifyTriggerListeners(Pair<Collider> collisionPair, bool isEntering)
		{
			// call the onTriggerEnter method for any relevant components
			if ( isEntering ) {
				var triggerWith = new TriggerWith( RefValueStorage< Collider >.GetID( collisionPair.Second ),
					collisionPair.Second.Entity!.Value );
				var triggerStayWith = new TriggerStayWith( triggerWith.ColliderId, triggerWith.Entity );
				_world.Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, triggerWith);
				_world.Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, triggerStayWith);
			}
			else {
				var triggerWith = new TriggerExitWith( RefValueStorage< Collider >.GetID( collisionPair.Second ),
					collisionPair.Second.Entity!.Value );
				_world.Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, triggerWith);
				_world.Unrelate< TriggerStayWith >( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value);
			}
			
			// also call it for the collider we moved onto if it wasn't destroyed by the first
			if ( collisionPair.Second.Entity != null ) {
				if ( isEntering ) {
					var triggerWith = new TriggerWith( RefValueStorage< Collider >.GetID( collisionPair.First ),
						collisionPair.First.Entity!.Value );
					var triggerStayWith = new TriggerStayWith( triggerWith.ColliderId, triggerWith.Entity );
					_world.Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, triggerWith );
					_world.Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, triggerStayWith );
				}
				else {
					var triggerWith = new TriggerExitWith( RefValueStorage< Collider >.GetID( collisionPair.First ),
						collisionPair.First.Entity!.Value );
					_world.Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, triggerWith );
					_world.Unrelate< TriggerStayWith >( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value );
				}
			}
		}
		
		void NotifyCollisionListeners(Pair<Collider> collisionPair, bool isEntering)
		{
			// call the onCollisionEnter method for any relevant components
			if ( isEntering ) {
				var collisionWith = new CollisionWith( RefValueStorage< Collider >.GetID( collisionPair.Second ),
					collisionPair.Second.Entity!.Value );
				var collisionStayWith = new CollisionStayWith( collisionWith.ColliderId, collisionWith.Entity );
				_world.Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, collisionWith);
				_world.Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, collisionStayWith);
				
				Log.Info( $"[ColliderHelper] [{Time.FrameCount}] {collisionPair.First.Entity.Value.GetName(_world)} Collision Enter -> {collisionPair.Second.Entity.Value.GetName(_world)}" );
			}
			else {
				var collisionWith = new CollisionExitWith( RefValueStorage< Collider >.GetID( collisionPair.Second ),
					collisionPair.Second.Entity!.Value );
				_world.Relate( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value, collisionWith);
				_world.Unrelate< CollisionStayWith >( collisionPair.First.Entity!.Value, collisionPair.Second.Entity!.Value);
				
				Log.Info( $"[ColliderHelper] [{Time.FrameCount}] {collisionPair.First.Entity.Value.GetName(_world)} Collision Exit -> {collisionPair.Second.Entity.Value.GetName(_world)}" );
			}
			
			// also call it for the collider we moved onto if it wasn't destroyed by the first
			if ( collisionPair.Second.Entity != null ) {
				if ( isEntering ) {
					var collisionWith = new CollisionWith( RefValueStorage< Collider >.GetID( collisionPair.First ),
						collisionPair.First.Entity!.Value );
					var collisionStayWith = new CollisionStayWith( collisionWith.ColliderId, collisionWith.Entity );
					_world.Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, collisionWith );
					_world.Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, collisionStayWith );
				}
				else {
					var collisionWith = new CollisionExitWith( RefValueStorage< Collider >.GetID( collisionPair.First ),
						collisionPair.First.Entity!.Value );
					_world.Relate( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value, collisionWith );
					_world.Unrelate< CollisionStayWith >( collisionPair.Second.Entity!.Value, collisionPair.First.Entity!.Value );
				}
			}
		}
	}
}
