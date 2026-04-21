using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

public sealed class SpriteEffectNoiseAnimatedSystem : MoonTools.ECS.System {

	private readonly Filter _filter;
	private readonly Filter _spriteEffectFilter;
	private readonly Game _game;
	
	// Track entities that had the effect component in the previous frame
	private readonly HashSet<Entity> _previousFrameEntities = new();

	public SpriteEffectNoiseAnimatedSystem( World world, Game game ) : base( world ) {
		// Filter for entities that have both SpriteEffectNoiseAnimated and SpriteMaterial
		_filter = FilterBuilder
				  .Include< SpriteEffectNoiseAnimated >()
				  .Include< SpriteMaterial >()
				  .Include< TransformMatrix >()
				  .Build();
		
		// Filter for entities that only have SpriteEffectNoiseAnimated (for detecting additions)
		_spriteEffectFilter = FilterBuilder
							  .Include< SpriteEffectNoiseAnimated >()
							  .Build();

		_game = game;
	}

	public override void Update( TimeSpan delta ) {
		// Create a set of current entities with SpriteEffectNoiseAnimated component
		var currentFrameEntities = new HashSet<Entity>();
		
		// Collect all entities with SpriteEffectNoiseAnimated component
		foreach ( var entity in _spriteEffectFilter.Entities ) {
			currentFrameEntities.Add( entity );
		}
		
		// Detect newly added components (entities in current frame but not in previous frame)
		foreach ( var entity in currentFrameEntities ) {
			if ( !_previousFrameEntities.Contains( entity ) ) {
				// Component was just added - ensure SpriteMaterial component exists and initialize it
				HandleComponentAdded( entity );
			}
		}
		
		// Detect removed components (entities in previous frame but not in current frame)
		foreach ( var entity in _previousFrameEntities ) {
			if ( !currentFrameEntities.Contains( entity ) ) {
				// Component was removed - clean up SpriteMaterial
				HandleComponentRemoved( entity );
			}
		}
		
		// Update all entities that currently have the effect component
		foreach ( var entity in _filter.Entities ) {
			UpdateEffectEntity( entity, delta );
		}
		
		// Update the previous frame entities set for next frame
		_previousFrameEntities.Clear();
		_previousFrameEntities.UnionWith( currentFrameEntities );
	}
	
	/// <summary>
	/// Handle when SpriteEffectNoiseAnimated component is added to an entity
	/// </summary>
	private void HandleComponentAdded( Entity entity ) {
		// Ensure the entity has SpriteMaterial component
		if ( !Has< SpriteMaterial >( entity ) ) {
			Set( entity, new SpriteMaterial() );
		}
		
		// Initialize the effect component's MaterialId if needed
		if ( Has< SpriteEffectNoiseAnimated >( entity ) ) {
			ref var spriteEffectNoiseAnimated = ref Get< SpriteEffectNoiseAnimated >( entity );
			if ( spriteEffectNoiseAnimated.MaterialId == -1 ) {
				var mat = Assets.MatSpriteNoiseAnimated.Clone();
				// var mat = Assets.MatSpriteCompressionFX.Clone();
				spriteEffectNoiseAnimated.MaterialId = RefValueStorage< Material >.GetID( mat );
			}
		}
	}
	
	/// <summary>
	/// Handle when SpriteEffectNoiseAnimated component is removed from an entity
	/// </summary>
	private void HandleComponentRemoved( Entity entity ) {
		// Set SpriteMaterial to null (no material ID)
		if ( Has< SpriteMaterial >( entity ) ) {
			Set( entity, new SpriteMaterial( Id: null ) );
		}
	}
	
	/// <summary>
	/// Update an entity that has the SpriteEffectNoiseAnimated component
	/// </summary>
	private void UpdateEffectEntity( Entity entity, TimeSpan delta ) {
		ref var spriteMaterial = ref Get< SpriteMaterial >( entity );
		ref var spriteEffectNoiseAnimated = ref Get< SpriteEffectNoiseAnimated >( entity );
		
		// Ensure MaterialId is initialized
		if ( spriteEffectNoiseAnimated.MaterialId == -1 ) {
			var mat = Assets.MatSpriteNoiseAnimated.Clone();
			// var mat = Assets.MatSpriteCompressionFX.Clone();
			spriteEffectNoiseAnimated.MaterialId = RefValueStorage< Material >.GetID( mat );
		}
		
		// Create uniform data for the shader
		var fragmentUniforms = new SpriteNoiseAnimatedUniforms
		{
			Distortion = spriteEffectNoiseAnimated.Distortion, // 扭曲强度 (0-1)
			Alpha = 0,                              // 透明度效果 (0-1)
			Time = ( float )_game.Time.Seconds,       // 使用Foster的时间系统
			_Padding = 0.0f
		};
		// var t = ( float )_game.Time.Seconds;
		// var fragmentUniforms = new SpriteCompressionFXUniforms {
		// 	Distortion = spriteEffectNoiseAnimated.Distortion,
		// 	Alpha = 0,
		// 	Time = new Vector4( t/20, t, t*2, t*3 ), // (t/20, t, t*2, t*3)
		// 	_Padding = 0.0f
		// };
		
		var material = RefValueStorage< Material >.GetValue( spriteEffectNoiseAnimated.MaterialId );
		
		// 设置uniform buffer数据到fragment shader (slot 0)
		material.Fragment.SetUniformBuffer( fragmentUniforms, 0 );

		spriteMaterial.Id = spriteEffectNoiseAnimated.MaterialId;
	}

}
