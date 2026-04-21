using MoonTools.ECS;
using Nez.UI;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025;

public class ActorHealthWidgetSystem : MoonTools.ECS.System, IDisposable {

	private readonly Filter _filter;
	private readonly Filter _destroyFilter;

	public ActorHealthWidgetSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< Transform >()
				  .Include< ActorHealth >()
				  .Include< ActorHealthWidget >()
				  .Build();
		
		_destroyFilter = FilterBuilder
						 .Include< ActorHealthWidget >()
						 .Include< PendingDestroy >()
						 .Build();
	}
	
	public void Dispose() {
		foreach ( var entity in _filter.Entities ) {
			ref var actorHealthWidget = ref Get< ActorHealthWidget >( entity );
			var widget = actorHealthWidget.WidgetId.GetRef< Element >() as WidgetActorHealth;
			widget.Remove();
			
			RefValueStorage< Element >.RemoveID( actorHealthWidget.WidgetId );
		}
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			ref var transform = ref Get< Transform >( entity );
			ref var actorHealth = ref Get< ActorHealth >( entity );
			ref var actorHealthWidget = ref Get< ActorHealthWidget >( entity );
			var widget = actorHealthWidget.WidgetId.GetRef< Element >() as WidgetActorHealth;

			if ( !Has< HealthGlitch >( entity ) ) {
				if ( actorHealth.Value > 0 ) {
					widget.Label.SetText( $"{actorHealth.Value}/{actorHealth.MaxValue}" );
				}
				else {
					widget.Label.SetText( string.Empty );
					widget.Label.SetVisible( false );
				}
			}
			else {
				if ( actorHealth.Value > 0 ) {
					widget.Label.SetText( $"{actorHealth.Value}/{actorHealth.MaxValue}" );
				}
				else {
					widget.Label.SetText( $"{actorHealth.Value}/+∞" );
				}
			}
			
			widget.MaxHealth = actorHealth.MaxValue;
			widget.CurrentHealth = actorHealth.Value;
			var screenCoordinates = widget.GetStage().StageToScreenCoordinates( transform.Position + actorHealthWidget.Pivot );
			widget.SetPosition( screenCoordinates );
		}

		foreach ( var entity in _destroyFilter.Entities ) {
			ref var actorHealthWidget = ref Get< ActorHealthWidget >( entity );
			var widget = actorHealthWidget.WidgetId.GetRef< Element >();
			widget.Remove();
		}
	}

	
}
