using MoonTools.ECS;
using Nez.UI;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025;

public class PlayerHealthWidgetSystem : MoonTools.ECS.System, IDisposable {

	private readonly Filter _filter;
	private readonly Filter _destroyFilter;

	public PlayerHealthWidgetSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< Transform >()
				  .Include< ActorHealth >()
				  .Include< PlayerHealthWidget >()
				  .Build();
		
		_destroyFilter = FilterBuilder
						 .Include< PlayerHealthWidget >()
						 .Include< PendingDestroy >()
						 .Build();
	}
	
	public void Dispose() {
		foreach ( var entity in _filter.Entities ) {
			ref var playerHealthWidget = ref Get< PlayerHealthWidget >( entity );
			var widget = playerHealthWidget.Id.GetRef< Element >() as WidgetPlayerHealth;
			widget.Remove();
			
			RefValueStorage< Element >.RemoveID( playerHealthWidget.Id );
		}
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			ref var actorHealth = ref Get< ActorHealth >( entity );
			ref var playerHealthWidget = ref Get< PlayerHealthWidget >( entity );
			var widget = playerHealthWidget.Id.GetRef< Element >() as WidgetPlayerHealth;
			widget.Label.SetText( $"HP: {actorHealth.Value} / {actorHealth.MaxValue}" );
			widget.MaxHealth = actorHealth.MaxValue;
			widget.CurrentHealth = actorHealth.Value;
		}

		foreach ( var entity in _destroyFilter.Entities ) {
			ref var actorExperience = ref Get< PlayerHealthWidget >( entity );
			var widget = actorExperience.Id.GetRef< Element >();
			widget.Remove();
		}
	}

	
}
