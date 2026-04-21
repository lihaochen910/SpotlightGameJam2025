using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

/// <summary>
/// Handles actor level up logic:
/// - Increases actor level when ActorLevelUpPending component is present
/// - For player entities, plays level up effect and then draws skill cards
/// - Shows card selection UI after effect delay
/// - Pauses game during card selection
/// </summary>
public sealed class ActorLevelUpSystem : MoonTools.ECS.System {

	private readonly Filter _filter;
	private readonly IServiceRegistry _services;
	private WidgetSelectCardSystem? _cardSelectionSystem;
	
	// State for handling level up effect and delayed card selection
	private Entity? _pendingCardSelectionEntity;
	private ISkillCard[]? _pendingCards;
	private float _effectDelay;
	private const float LEVEL_UP_EFFECT_DELAY = 1f; // Delay in seconds before showing card selection

	public ActorLevelUpSystem( World world, IServiceRegistry services ) : base( world ) {
		_services = services;
		_filter = FilterBuilder
				  .Include< ActorLevel >()
				  .Include< ActorLevelUpPending >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		// Lazy initialization of card selection system
		if ( _cardSelectionSystem == null ) {
			_cardSelectionSystem = _services.GetService<WidgetSelectCardSystem>();
		}
		
		// Handle delayed card selection after level up effect
		if ( _pendingCardSelectionEntity.HasValue && _pendingCards != null ) {
			_effectDelay -= (float)delta.TotalSeconds;
			if ( _effectDelay <= 0f ) {
				// Show card selection UI after effect delay
				_cardSelectionSystem?.ShowCardSelection( _pendingCardSelectionEntity.Value, _pendingCards );
				_pendingCardSelectionEntity = null;
				_pendingCards = null;
			}
		}
		
		foreach ( var entity in _filter.Entities ) {
			ref var actorLevel = ref Get< ActorLevel >( entity );
			ref var actorLevelUpPending = ref Get< ActorLevelUpPending >( entity );

			// Increase level
			actorLevel.Value += actorLevelUpPending.Add;
			
			Log.Info( $"[ActorLevelUpSystem] Entity leveled up to level {actorLevel.Value}" );
			
			// Check if this is a player entity
			bool isPlayer = Has< Player >( entity );
			if ( isPlayer ) {
				// Get player position for effect
				if ( Has< Components.Transform >( entity ) ) {
					var transform = Get< Components.Transform >( entity );
					// Play level up effect at player position
					GameplayEffectHelper.LevelUpEffect( transform.Position + new Vector2( 7.6f, -6.5f ), World );
					Log.Info( "[ActorLevelUpSystem] Level up effect spawned" );
				}
				
				// Try to draw skill cards
				var drawnCards = SkillCardHelper.DrawCard( entity, World, maxCards: 2 );
				if ( drawnCards.Length > 0 ) {
					// Store cards and set up delayed card selection
					Log.Info( $"[ActorLevelUpSystem] Drew {drawnCards.Length} skill cards for player, waiting for effect" );
					_pendingCardSelectionEntity = entity;
					_pendingCards = drawnCards;
					_effectDelay = LEVEL_UP_EFFECT_DELAY;
				}
				else {
					// No cards available - branch logic for future handling
					Log.Info( "[ActorLevelUpSystem] No skill cards available to draw" );
					// TODO: Add custom logic here for when no cards are available
					// For example: grant alternative rewards, show different UI, etc.
				}
			}
			
			// Remove pending component
			Remove<ActorLevelUpPending>( entity );
		}
	}
}
