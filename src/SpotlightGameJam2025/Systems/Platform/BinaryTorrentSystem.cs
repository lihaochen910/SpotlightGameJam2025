using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;
/*
 * TODO: 重新设计并实现一个不断移动的Deadzone
BinaryTorrent实体起始位置在0,57f，当高度上升到0,-1.5f时，DamageCaster会接触到玩家
*/
public sealed class BinaryTorrentSystem : MoonTools.ECS.System {
	
	// Initial Y position when Height = 0
	private const float InitialYPosition = 57f;
	private const float MaxYPosition = -1.2f;
	// Initial X position (centered at 0)
	private const float XPosition = 0f;
	
	private readonly Filter _filter;
	private readonly Filter _platformFilter;
	
	public BinaryTorrentSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< BinaryTorrent >()
				  .Include< Transform >()
				  .Exclude< PendingDestroy >()
				  .Build();
		
		_platformFilter = FilterBuilder
						  .Include< Platform >()
						  .Include< PlatformController >()
						  .Include< MassSensor >()
						  .Build();
	}

	public override void Update( TimeSpan delta ) {
		var deltaTime = delta.Milliseconds / 1000f;

		if ( _platformFilter.Empty ) {
			return;
		}

		var platformEntity = _platformFilter.NthEntity( 0 );
		ref var platform = ref Get< Platform >( platformEntity );
		ref var platfrormMassSensor = ref Get< MassSensor >( platformEntity );
		var platformPressureValue = platfrormMassSensor.SupportMass / platform.MassThreshold;
		
		// Calculate torrent speed multiplier based on platform pressure
		float speedMultiplier = 0f;
		
		if ( platformPressureValue < 1.0f ) {
			// When pressure is below 100%, torrent retreats (negative multiplier)
			// Retreat speed is proportional to how low the pressure is
			// At 0% pressure: -0.5 (retreat at 50% speed)
			// At 99% pressure: approaches 0 (almost no retreat)
			speedMultiplier = -0.5f * ( 1.0f - platformPressureValue );
		}
		else {
			// When pressure is >= 100%, torrent rises
			// Speed increases with pressure, capped at 1.0 (full speed)
			// At 100% pressure: 0.2 (rise at 20% speed)
			// At 200% pressure: 1.0 (rise at 100% speed - max)
			float excessPressure = platformPressureValue - 1.0f;
			speedMultiplier = Math.Min( 0.2f + excessPressure * 0.8f, 1.0f );
		}
		
		foreach ( var entity in _filter.Entities ) {
			ref var binaryTorrent = ref World.Get< BinaryTorrent >( entity );
			ref var transform = ref World.Get< Transform >( entity );
			
			// Update logical height using same unit as PlatformControlSystem
			// Height increases as binary torrent rises (positive speedMultiplier)
			// Height decreases when torrent retreats (negative speedMultiplier)
			float heightDelta = binaryTorrent.Speed / 100f * deltaTime * speedMultiplier;
			binaryTorrent.Height += heightDelta;
			
			// Clamp height to prevent retreating below initial position
			binaryTorrent.Height = Math.Max( 0f, binaryTorrent.Height );
			
			// Convert logical height to actual Y position
			// As height increases, Y position decreases (moving upward)
			float actualYPosition = InitialYPosition - binaryTorrent.Height;
			
			// Update transform position based on logical height
			transform.Position = new Vector2( XPosition, actualYPosition );
		}
	}

}
