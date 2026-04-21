using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025.Template;

public sealed class XXSystem : MoonTools.ECS.System {

	private readonly Filter _filter;

	public XXSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< Transform >()
				  .Exclude< PendingDestroy >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		var deltaTime = delta.Milliseconds / 1000f;

		foreach ( var entity in _filter.Entities ) {
			ref var transform = ref World.Get< Transform >( entity );
			
			
		}
	}

}
