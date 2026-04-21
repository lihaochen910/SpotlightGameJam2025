using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

public sealed class ActorLevelExpSystem : MoonTools.ECS.System {

	private readonly Filter _filter;

	public ActorLevelExpSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< ActorLevel >()
				  .Include< ActorExperience >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		var deltaTime = delta.Milliseconds / 1000f;

		foreach ( var entity in _filter.Entities ) {
			ref var actorLevel = ref Get< ActorLevel >( entity );
			ref var actorExperience = ref Get< ActorExperience >( entity );

			if ( actorExperience.Value >= actorExperience.Required ) {
				var currentLevel = actorLevel.Value;
				var levelToUp = 0;

				while ( actorExperience.Value >= actorExperience.Required ) {
					actorExperience.Value -= actorExperience.Required;
					levelToUp++;
					currentLevel++;

					actorExperience.Required = GetLevelRequired( currentLevel );
				}

				if ( levelToUp > 0 ) {
					actorExperience.Value = 0;
					
					if ( !Has< ActorLevelUpPending >( entity ) ) {
						Set( entity, new ActorLevelUpPending() );
					}

					ref var actorLevelUpPending = ref World.Get< ActorLevelUpPending >( entity );
					actorLevelUpPending.Add = currentLevel - actorLevel.Value;
				}
			}
		}
	}

	private static int GetLevelRequired( int level ) {
		return level * 2;
	}

}
