using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;


namespace SpotlightGameJam2025;

public sealed class MassSensorSystem : MoonTools.ECS.System {

	private readonly Filter _filter;
	private List< Entity > _list;

	public MassSensorSystem( World world ) : base( world ) {
		_filter = FilterBuilder
					  .Include< MassSensor >()
					  // .Include< ArcadeRigidbody >()
					  // .Include< ArcadeRigidbodyState >()
					  .Build();

		_list = new List< Entity >();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			ref var massSensor = ref Get< MassSensor >( entity );
			
			// foreach ( var inRelation in InRelations< CollisionWith >( entity ) ) {
			// 	if ( Has< Mass >( inRelation ) ) {
			// 		var mass = Get< Mass >( inRelation );
			// 		massSensor.SupportMass += mass.Value;
			// 	}
			// }
			//
			// foreach ( var inRelation in InRelations< CollisionExitWith >( entity ) ) {
			// 	if ( Has< Mass >( inRelation ) ) {
			// 		var mass = Get< Mass >( inRelation );
			// 		massSensor.SupportMass -= mass.Value;
			// 	}
			// }
			//
			massSensor.SupportMass = 0f;
			
			// _list.Clear();
			// MovingPlatformSystem.GetAllRidingActors( entity, World, ref _list );
			//
			// foreach ( var ridingEntity in _list ) {
			// 	if ( Has< Mass >( ridingEntity ) ) {
			// 		var mass = Get< Mass >( ridingEntity );
			// 		massSensor.SupportMass += mass.Value;
			// 	}
			// }
			
			foreach ( var inRelation in InRelations< CollisionStayWith >( entity ) ) {
				if ( Has< Mass >( inRelation ) ) {
					var mass = Get< Mass >( inRelation );
					massSensor.SupportMass += mass.Value;
				}
			}
		}
	}
	
}
