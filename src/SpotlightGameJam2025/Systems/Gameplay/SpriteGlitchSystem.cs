using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;


namespace SpotlightGameJam2025;

// TODO: 查看SpriteGlitch组件参数并实现SpriteGlitchSystem
// ApplyInterval为生效间隔，ApplyDuration为生效持续时间，Timer为状态计时器
// 当SpriteGlitch开始生效时，查找目标Entity的SpriteEntity，在SpriteEntity上挂载组件SpriteEffectNoiseAnimated
public sealed class SpriteGlitchSystem : MoonTools.ECS.System {

	private readonly Filter _filter;

	public SpriteGlitchSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< SpriteGlitch >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		var deltaTime = (float)delta.TotalSeconds;

		foreach ( var entity in _filter.Entities ) {
			ref var spriteGlitch = ref World.Get< SpriteGlitch >( entity );
			
			// Get current active state before updating timer
			var wasActive = spriteGlitch.IsActive();
			
			// Update timer
			var newTimer = spriteGlitch.Timer + deltaTime;
			
			// Check if we need to reset the timer
			if (newTimer >= spriteGlitch.ApplyInterval + spriteGlitch.ApplyDuration) {
				newTimer = 0f; // Reset timer to restart the cycle
			}
			
			// Update the component with new timer
			spriteGlitch = spriteGlitch with { Timer = newTimer };
			World.Set( entity, spriteGlitch );
			
			// Check if active state changed
			var isActive = spriteGlitch.IsActive();
			
			// Apply effect if just became active
			if (!wasActive && isActive) {
				ApplyGlitchEffect( entity );
			}
			// Remove effect if just became inactive
			else if (wasActive && !isActive) {
				RemoveGlitchEffect( entity );
			}
		}
	}
	
	/// <summary>
	/// Apply glitch effect to sprite entity
	/// </summary>
	private void ApplyGlitchEffect( Entity entity ) {
		var spriteEntity = FindSpriteEntity( entity );
		if ( spriteEntity == null ) return;
		
		// Add noise effect to sprite if it doesn't already have it
		if ( !Has< SpriteEffectNoiseAnimated >( spriteEntity.Value ) ) {
			Set( spriteEntity.Value, new SpriteEffectNoiseAnimated( Distortion: 1f ) );
		}
	}
	
	/// <summary>
	/// Remove glitch effect from sprite entity
	/// </summary>
	private void RemoveGlitchEffect( Entity entity ) {
		var spriteEntity = FindSpriteEntity( entity );
		if ( spriteEntity == null ) return;
		
		// Remove noise effect from sprite if it has it
		Remove< SpriteEffectNoiseAnimated >( spriteEntity.Value );
	}
	
	/// <summary>
	/// Find the sprite entity that is a child of the given entity
	/// </summary>
	private Entity? FindSpriteEntity( Entity entity ) {
		var relations = World.OutRelations< TransformParentChildRelation >( entity );
		foreach ( var relation in relations ) {
			if ( World.GetTag( relation ) == Game.TAG_Sprite ) {
				return relation;
			}
		}
		return null;
	}

}
