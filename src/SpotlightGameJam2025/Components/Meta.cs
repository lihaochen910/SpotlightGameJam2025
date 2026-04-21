using MoonTools.ECS;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025.Components;

public readonly record struct EntityName( int Id );

// this Entity will destroy on next frame
public record struct PendingDestroy( int Frame = 0 );


public static class EntityNameExtensions {

	public static void SetName( this Entity entity, string name, World world ) {
		var nameId = RefValueStorage< string >.GetID( name );
		world.Set( entity, new EntityName( nameId ) );
	}
	
	public static string GetName( this Entity entity, World world ) {
		if ( world.Has< EntityName >( entity ) ) {
			return world.Get< EntityName >( entity ).Id.GetRef< string >();
		}

		return null;
	}
	
}
