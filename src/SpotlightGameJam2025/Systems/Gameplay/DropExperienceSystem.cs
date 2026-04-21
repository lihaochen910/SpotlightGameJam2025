using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

public sealed class DropExperienceSystem : MoonTools.ECS.System {

	private readonly Filter _filter;

	public DropExperienceSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< DropExperienceWhenDestroy >()
				  .Include< PendingDestroy >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			var expEntity = CreateEntity();
			Set( expEntity, new DroppedExperience( Get< DropExperienceWhenDestroy >( entity ).Value ) );
		}
	}
	
}


public sealed class DropExperienceCollectorSystem : MoonTools.ECS.System {

	private readonly Filter _droppedFilter;
	private readonly Filter _collectorFilter;

	public DropExperienceCollectorSystem( World world ) : base( world ) {
		_collectorFilter = FilterBuilder
						   .Include< DropExperienceCollector >()
						   .Include< ActorExperience >()
						   .Build();
		
		_droppedFilter = FilterBuilder
						 .Include< DroppedExperience >()
						 .Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var expEntity in _droppedFilter.Entities ) {
			ref var droppedExp = ref Get< DroppedExperience >( expEntity );

			foreach ( var collectorEntity in _collectorFilter.Entities ) {
				ref var actorExp = ref Get< ActorExperience >( collectorEntity );
				actorExp.Value += droppedExp.Value;
			}
			
			Destroy( expEntity );
		}
	}
	
}
