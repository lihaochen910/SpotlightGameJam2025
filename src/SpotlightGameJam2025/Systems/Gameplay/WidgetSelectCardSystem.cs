using Foster.Framework;
using MoonTools.ECS;
using Nez;
using Nez.UI;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using SpotlightGameJam2025.UI;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

/// <summary>
/// System that manages the card selection UI workflow:
/// - Shows the card selection UI when triggered
/// - Handles keyboard navigation (arrow keys to switch, jump key to confirm)
/// - Adds selected card to player and closes UI
/// - Pauses/resumes game state
/// </summary>
[DoNotPause] // This system should run even when game is paused
public sealed class WidgetSelectCardSystem : MoonTools.ECS.System, IDisposable {

	private readonly IServiceRegistry _services;
	private Game _game;
	
	private Entity? _cardSelectionUIEntity;
	private WidgetSelectCard? _widgetSelectCard;
	private Entity? _playerEntity;
	private ISkillCard[]? _currentCards;
	
	private bool _isActive = false;
	private float _inputCooldown = 0f;
	private const float INPUT_COOLDOWN_DURATION = 0.3f; // Cooldown in seconds to prevent accidental input

	public WidgetSelectCardSystem( World world, IServiceRegistry services ) : base( world ) {
		_services = services;
		_game = _services.GetService<Game>();
	}
	
	public void Dispose() {
		_services.RemoveService( this );
	}

	public override void Update( TimeSpan delta ) {
		if ( !_isActive ) {
			return;
		}
		
		// Update input cooldown timer
		if ( _inputCooldown > 0f ) {
			_inputCooldown -= (float)delta.TotalSeconds;
		}
		
		// Update UI animations
		if ( _widgetSelectCard != null ) {
			var deltaTime = delta.Milliseconds / 1000f;
			_widgetSelectCard.UpdateAnimation( deltaTime );
		}
		
		// Handle input for card navigation
		HandleInput();
	}
	
	/// <summary>
	/// Shows the card selection UI with the given cards for the specified player
	/// </summary>
	public void ShowCardSelection( Entity player, ISkillCard[] cards ) {
		if ( cards == null || cards.Length == 0 ) {
			Log.Warning( "[WidgetSelectCardSystem] No cards to show" );
			return;
		}
		
		_playerEntity = player;
		_currentCards = cards;
		
		// Create UI if it doesn't exist
		if ( _cardSelectionUIEntity == null ) {
			CreateCardSelectionUI();
		}
		
		// Show the UI
		if ( _widgetSelectCard != null ) {
			_widgetSelectCard.SetCards( cards );
			_widgetSelectCard.SetVisible( true );
			_isActive = true;
			
			// Set input cooldown to prevent accidental confirmation
			_inputCooldown = INPUT_COOLDOWN_DURATION;
			
			// Pause the game
			_game?.Pause();
			
			Log.Info( $"[WidgetSelectCardSystem] Showing {cards.Length} cards for selection" );
		}
	}
	
	/// <summary>
	/// Hides the card selection UI and resumes the game
	/// </summary>
	public void HideCardSelection() {
		if ( _cardSelectionUIEntity != null ) {
			
		}
		if ( _widgetSelectCard != null ) {
			_widgetSelectCard.SetVisible( false );
		}
		
		_isActive = false;
		_playerEntity = null;
		_currentCards = null;
		
		// Resume the game
		_game?.Resume();
		
		// Log.Info( "[WidgetSelectCardSystem] Card selection closed, game resumed" );
	}
	
	private void CreateCardSelectionUI() {
		// Find overlay UI layer
		var overlayContainer = _services.GetService<Game>().GameplayState.FindUILayer( EUILayer.Overlay );
		if ( overlayContainer == null ) {
			Log.Error( "[WidgetSelectCardSystem] Cannot find Overlay UI layer" );
			return;
		}
		
		// Create UI entity
		_cardSelectionUIEntity = CreateEntity();
		_cardSelectionUIEntity.Value.SetName( "CardSelectionUI", World );
		Set( _cardSelectionUIEntity.Value, new Transform() );
		
		// // Get overlay container
		// var overlayElement = Get<UIElement>( overlayUIEntity.Value );
		// var overlayContainer = overlayElement.TryGet() as Group;
		// if ( overlayContainer == null ) {
		// 	Log.Error( "[WidgetSelectCardSystem] Overlay container is not a Group" );
		// 	return;
		// }
		
		// Create widget
		_widgetSelectCard = new WidgetSelectCard();
		_widgetSelectCard.SetVisible( false ); // Initially hidden
		overlayContainer.AddElement( _widgetSelectCard );

		// Set up event handler
		_widgetSelectCard.OnCardSelected += OnCardConfirmed;
		
		// Store reference
		Set( _cardSelectionUIEntity.Value, new UIElement( RefValueStorage<Element>.GetID( _widgetSelectCard ) ) );
		// Relate( overlayUIEntity.Value, _cardSelectionUIEntity.Value, new TransformParentChildRelation() );
		
		// Log.Info( "[WidgetSelectCardSystem] Card selection UI created" );
	}
	
	private void HandleInput() {
		if ( !_isActive || _widgetSelectCard == null ) {
			return;
		}
		
		var controls = _game.Controls;
		
		// Navigate left (using Move stick)
		var moveValue = controls.Move.Value;
		if ( moveValue.X < -0.5f && !_hasNavigatedThisFrame ) {
			_widgetSelectCard.SelectPrevious();
			_hasNavigatedThisFrame = true;
		}
		// Navigate right
		else if ( moveValue.X > 0.5f && !_hasNavigatedThisFrame ) {
			_widgetSelectCard.SelectNext();
			_hasNavigatedThisFrame = true;
		}
		// Reset navigation flag when stick returns to neutral
		else if ( Math.Abs( moveValue.X ) < 0.3f ) {
			_hasNavigatedThisFrame = false;
		}
		
		// Confirm selection with jump button (only if cooldown has expired)
		if ( controls.Jump.Pressed && _inputCooldown <= 0f ) {
			_widgetSelectCard.ConfirmSelection();
		}
	}
	
	private bool _hasNavigatedThisFrame = false;
	
	private void OnCardConfirmed( ISkillCard selectedCard ) {
		if ( _playerEntity == null ) {
			Log.Error( "[WidgetSelectCardSystem] Player entity is invalid" );
			HideCardSelection();
			return;
		}
		
		// Add card to player's inventory
		var success = _playerEntity.Value.AddSkillCard( World, selectedCard );
		if ( success ) {
			// Log.Info( $"[WidgetSelectCardSystem] Card added to player: {SkillCardHelper.GetSkillCardName( selectedCard )}" );
			// Log.Info( $"[WidgetSelectCardSystem] added: {selectedCard.GetType().Name}" );
		}
		else {
			Log.Warning( $"[WidgetSelectCardSystem] Failed to add card to player: {SkillCardHelper.GetSkillCardName( selectedCard )}" );
		}
		
		// Close UI and resume game
		HideCardSelection();
	}

	
}
