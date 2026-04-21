using Nez;


namespace SpotlightGameJam2025.Utilities;

public static class ColliderExt {

	public static void SetupActorLayer( this Collider collider ) {
		collider.IsTrigger = false;
		Flags.SetFlagExclusive(ref collider.PhysicsLayer, Game.PL_Actor);
		var flags = 0;
		Flags.SetFlag( ref flags, Game.PL_Trigger );
		Flags.SetFlag( ref flags, Game.PL_Platform );
		Flags.SetFlag( ref flags, Game.PL_MovePlatform );
		collider.CollidesWithLayers = flags;
	}
	
	public static void SetupDamageLayer( this Collider collider ) {
		collider.IsTrigger = true;
		Flags.SetFlagExclusive(ref collider.PhysicsLayer, Game.PL_Damage);
		var flags = 0;
		Flags.SetFlag( ref flags, Game.PL_Actor );
		collider.CollidesWithLayers = flags;
	}
	
	public static void SetupPlatformLayer( this Collider collider ) {
		collider.IsTrigger = false;
		Flags.SetFlagExclusive(ref collider.PhysicsLayer, Game.PL_Platform);
		var flags = 0;
		Flags.SetFlag( ref flags, Game.PL_Actor );
		collider.CollidesWithLayers = flags;
	}
	
	public static void SetupMovePlatformLayer( this Collider collider ) {
		collider.IsTrigger = false;
		Flags.SetFlagExclusive(ref collider.PhysicsLayer, Game.PL_MovePlatform);
		var flags = 0;
		Flags.SetFlag( ref flags, Game.PL_Actor );
		collider.CollidesWithLayers = flags;
	}
	
	public static void SetupTriggerLayer( this Collider collider ) {
		collider.IsTrigger = true;
		Flags.SetFlagExclusive(ref collider.PhysicsLayer, Game.PL_Trigger);
		var flags = 0;
		Flags.SetFlag( ref flags, Game.PL_Actor );
		collider.CollidesWithLayers = flags;
	}
	
}
