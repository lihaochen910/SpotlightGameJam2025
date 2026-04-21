using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;


namespace SpotlightGameJam2025;

public class EntityPendingDestroySystem : MoonTools.ECS.System {
	
	private readonly Filter _filter;

	public EntityPendingDestroySystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< PendingDestroy >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {

		foreach ( var entity in _filter.Entities ) {
			ref var pendingDestroy = ref Get< PendingDestroy >( entity );
			if ( pendingDestroy.Frame > 0 ) {

				if ( Has< BoxCollider >( entity ) ) {
					var boxColliderComponent = Get< BoxCollider >( entity );
					var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id );
					// boxCollider.Entity = null;
					Physics.RemoveCollider( boxCollider );
					RefValueStorage< Nez.Collider >.RemoveID( boxColliderComponent.Id );
				}
				
				Destroy( entity );
				// Log.Info( $"[{Time.FrameCount}] Destroy: {entity.ID} {entity.GetName(World)}" );
				continue;
			}
			
			pendingDestroy.Frame += 1;
			// Log.Info( $"[{Time.FrameCount}] PendingDestroy: {entity.ID} {entity.GetName(World)}" );
		}

	}
	
}
