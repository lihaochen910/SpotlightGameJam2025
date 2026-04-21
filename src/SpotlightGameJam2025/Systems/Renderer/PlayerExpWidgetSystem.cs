using MoonTools.ECS;
using Nez.UI;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025;

public class PlayerExpWidgetSystem : MoonTools.ECS.System, IDisposable {

	private readonly Filter _filter;
	private readonly Filter _destroyFilter;

	public PlayerExpWidgetSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< Transform >()
				  .Include< ActorExperience >()
				  .Include< PlayerExpWidget >()
				  .Build();
		
		_destroyFilter = FilterBuilder
						 .Include< PlayerExpWidget >()
						 .Include< PendingDestroy >()
						 .Build();
	}
	
	public void Dispose() {
		foreach ( var entity in _filter.Entities ) {
			ref var actorExpWidget = ref Get< PlayerExpWidget >( entity );
			var widget = actorExpWidget.WidgetId.GetRef< Element >();
			widget.Remove();
			
			RefValueStorage< Element >.RemoveID( actorExpWidget.WidgetId );
		}
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			ref var actorExperience = ref Get< ActorExperience >( entity );
			ref var actorExpWidget = ref Get< PlayerExpWidget >( entity );
			var widget = actorExpWidget.WidgetId.GetRef< Element >() as WidgetPlayerExp;
			widget.Label.SetText( $"Exp: {actorExperience.Value:0} / {actorExperience.Required:0}" );
			widget.CurrentExp = actorExperience.Value;
			widget.RequiredExp = actorExperience.Required;
		}

		foreach ( var entity in _destroyFilter.Entities ) {
			ref var actorExperience = ref Get< PlayerExpWidget >( entity );
			var widget = actorExperience.WidgetId.GetRef< Element >();
			widget.Remove();
		}
	}
	
}
