using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;


namespace SpotlightGameJam2025.Utilities;

public static class WorldExt {

	public static void PendingDestroy( this World world, in Entity entity ) {
		world.Set( entity, new PendingDestroy() );
		
		void RecursiveDestroyChildren( Entity ent ) {
			foreach ( var outRelation in world.OutRelations< TransformParentChildRelation >( ent ) ) {
				world.Set( outRelation, new PendingDestroy() );

				RecursiveDestroyChildren( outRelation );
			}
		}

		RecursiveDestroyChildren( entity );
	}
	
}
