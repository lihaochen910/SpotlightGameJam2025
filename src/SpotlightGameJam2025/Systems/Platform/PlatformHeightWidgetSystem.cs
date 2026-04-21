using System.Text;
using MoonTools.ECS;
using Nez.UI;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025;

public class PlatformHeightWidgetSystem : MoonTools.ECS.System, IDisposable {

	private readonly Filter _filter;
	private readonly Filter _destroyFilter;
	private readonly StringBuilder _labelTextBuilder = new ();

	public PlatformHeightWidgetSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< Transform >()
				  .Include< Platform >()
				  .Include< PlatformController >()
				  .Include< PlatformHeight >()
				  .Include< PlatformHeightWidget >()
				  .Build();
		
		_destroyFilter = FilterBuilder
						 .Include< PlatformHeightWidget >()
						 .Include< PendingDestroy >()
						 .Build();
	}
	
	public void Dispose() {
		foreach ( var entity in _filter.Entities ) {
			ref var platformHeightWidget = ref Get< PlatformHeightWidget >( entity );
			var widget = platformHeightWidget.Id.GetRef< Element >();
			widget.Remove();
			
			RefValueStorage< Element >.RemoveID( platformHeightWidget.Id );
		}
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			ref var platform = ref Get< Platform >( entity );
			ref var platformController = ref Get< PlatformController >( entity );
			ref var platformHeight = ref Get< PlatformHeight >( entity );
			ref var platformHeightWidget = ref Get< PlatformHeightWidget >( entity );
			var platformHeightValue = platformHeight.Value;
			
			var platformPressureValue = 0f;
			if ( Has< MassSensor >( entity ) ) {
				ref var massSensor = ref Get< MassSensor >( entity );
				platformPressureValue = massSensor.SupportMass / platform.MassThreshold;
			}
			
			var widget = platformHeightWidget.Id.GetRef< Element >() as Label;
			_labelTextBuilder.Clear();
			_labelTextBuilder.AppendLine( $"当前高度: {platformHeightValue:0.0}m" );
			_labelTextBuilder.AppendLine();
			_labelTextBuilder.AppendLine( $"平台压力: {platformPressureValue * 100}%" );
			_labelTextBuilder.AppendLine();
			if ( platformController.RuntimeVelocity > 0f ) {
				_labelTextBuilder.AppendLine( "平台状态: 下降中" );
			}
			else {
				_labelTextBuilder.AppendLine( "平台状态: 上升中" );
			}
			
			widget.SetText( _labelTextBuilder.ToString() );
		}

		foreach ( var entity in _destroyFilter.Entities ) {
			ref var platformHeightWidget = ref Get< PlatformHeightWidget >( entity );
			var widget = platformHeightWidget.Id.GetRef< Element >();
			widget.Remove();
		}
	}
	
}
