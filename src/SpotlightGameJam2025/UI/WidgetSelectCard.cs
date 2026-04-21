using System.Numerics;
using Foster.Framework;
using Nez.Textures;
using Nez.UI;
using SpotlightGameJam2025.Components;
using Image = Nez.UI.Image;
using Sprite = Nez.Textures.Sprite;


namespace SpotlightGameJam2025.UI;

/// <summary>
/// Widget for displaying and selecting skill cards
/// - Background: Full-screen semi-transparent black
/// - Title: "选择一个强化" displayed at top
/// - Cards: Displayed horizontally in the center
/// - Navigation hints: Displayed at bottom
/// - Card layout: Card sprite, skill name (green), description (white), selection border (cyan with breathing animation)
/// </summary>
public class WidgetSelectCard : Group {

	// Background for full-screen semi-transparent overlay
	private readonly Image _backgroundOverlay;
	
	// Title label
	private readonly Label _titleLabel;
	
	// Container for centered card layout
	private readonly Container _centerContainer;
	private readonly HorizontalGroup _horizontalGroup;
	
	// Navigation hints label
	private readonly Label _hintsLabel;
	
	// Card containers and buttons
	private CardButton[] _cardButtons;
	private ISkillCard[] _skillCards;
	
	// Current selected index
	private int _selectedIndex = 0;
	
	// Animation timer for breathing effect
	private float _breathingTimer = 0f;
	
	/// <summary>
	/// Event triggered when a card is selected
	/// </summary>
	public event Action<ISkillCard>? OnCardSelected;

	public WidgetSelectCard() {
		SetTouchable( Touchable.Enabled );
		FillParent = true;
		
		// Create full-screen semi-transparent black background
		_backgroundOverlay = new Image( new PrimitiveDrawable( new Color( 0, 0, 0, 220 ) ) );
		_backgroundOverlay.FillParent = true;
		AddElement( _backgroundOverlay );
		
		// Create title label at top
		_titleLabel = new Label( "选择一个强化", new LabelStyle {
			Font = Assets.PixelFont,
			FontColor = Color.White,
			FontScale = 3f
		} );
		_titleLabel.SetAlignment( Align.Center );
		_titleLabel.SetPosition( 640f, 80f ); // Centered horizontally, near top
		AddElement( _titleLabel );
		
		// Create center container for cards
		_centerContainer = new Container();
		_centerContainer.FillParent = true;
		
		_horizontalGroup = new HorizontalGroup();
		_horizontalGroup.SetSpacing( 100f ); // Spacing between cards
		
		_centerContainer.SetElement( _horizontalGroup );
		AddElement( _centerContainer );
		_centerContainer.SetPosition( new Vector2( 20, 0f ) );
		
		// Create navigation hints label at bottom
		_hintsLabel = new Label( "方向键左右切换卡牌，跳跃键确认选择", new LabelStyle {
			Font = Assets.PixelFont,
			FontColor = new Color( 200, 200, 200, 255 ),
			FontScale = 1.5f
		} );
		_hintsLabel.SetAlignment( Align.Center );
		_hintsLabel.SetPosition( 640f, 650f ); // Centered horizontally, near bottom
		AddElement( _hintsLabel );
	}
	
	/// <summary>
	/// Initialize the widget with skill cards
	/// </summary>
	public void SetCards( ISkillCard[] cards ) {
		if ( cards == null || cards.Length == 0 ) {
			return;
		}
		
		_skillCards = cards;
		_cardButtons = new CardButton[cards.Length];
		_horizontalGroup.ClearChildren();
		
		for ( var i = 0; i < cards.Length; i++ ) {
			var card = cards[i];
			var cardButton = new CardButton( card );
			_cardButtons[i] = cardButton;
			
			var index = i; // Capture for closure
			cardButton.OnClicked += _ => {
				SelectCard( index );
			};
			
			_horizontalGroup.AddElement( cardButton );
		}
		
		// Select first card by default
		_selectedIndex = 0;
		UpdateSelection();
	}
	
	/// <summary>
	/// Navigate to previous card
	/// </summary>
	public void SelectPrevious() {
		if ( _cardButtons == null || _cardButtons.Length == 0 ) return;
		
		_selectedIndex--;
		if ( _selectedIndex < 0 ) {
			_selectedIndex = _cardButtons.Length - 1;
		}
		UpdateSelection();
	}
	
	/// <summary>
	/// Navigate to next card
	/// </summary>
	public void SelectNext() {
		if ( _cardButtons == null || _cardButtons.Length == 0 ) return;
		
		_selectedIndex++;
		if ( _selectedIndex >= _cardButtons.Length ) {
			_selectedIndex = 0;
		}
		UpdateSelection();
	}
	
	/// <summary>
	/// Confirm current selection
	/// </summary>
	public void ConfirmSelection() {
		if ( _cardButtons == null || _cardButtons.Length == 0 || _selectedIndex < 0 || _selectedIndex >= _skillCards.Length ) {
			return;
		}
		
		OnCardSelected?.Invoke( _skillCards[_selectedIndex] );
	}
	
	private void SelectCard( int index ) {
		_selectedIndex = index;
		UpdateSelection();
		ConfirmSelection();
	}
	
	private void UpdateSelection() {
		if ( _cardButtons == null ) return;
		
		for ( var i = 0; i < _cardButtons.Length; i++ ) {
			_cardButtons[i].SetSelected( i == _selectedIndex );
		}
	}
	
	/// <summary>
	/// Update animation timers
	/// </summary>
	public void UpdateAnimation( float deltaTime ) {
		_breathingTimer += deltaTime;
		
		// Update selected card breathing animation
		if ( _cardButtons != null && _selectedIndex >= 0 && _selectedIndex < _cardButtons.Length ) {
			_cardButtons[_selectedIndex].UpdateBreathingAnimation( _breathingTimer );
		}
	}
	
	/// <summary>
	/// Individual card button component
	/// </summary>
	private class CardButton : Container {
		
		private readonly VerticalGroup _contentGroup;
		private readonly Container _cardImageContainer;
		private readonly Label _nameLabel;
		private readonly Label _descriptionLabel;
		
		private bool _isSelected = false;
		private PrimitiveDrawable _borderDrawable;
		
		public event Action<CardButton>? OnClicked;
		
		public CardButton( ISkillCard skillCard ) {
			SetTouchable( Touchable.Enabled );
			
			// Create border drawable for breathing animation
			// This will be set as background of the Container (this)
			_borderDrawable = new PrimitiveDrawable( Color.Cyan, 8f );
			_borderDrawable.UseFilledRect = false;
			_borderDrawable.Thickness = 4f;
			
			// Create content group that holds all elements
			_contentGroup = new VerticalGroup();
			_contentGroup.SetSpacing( 12f );
			
			// Card image container
			_cardImageContainer = new Container();
			var cardSprite = new Sprite( Assets.Card );
			cardSprite.Origin = new Vector2( 0f, 0f );
			var cardImage = new Image( new SpriteDrawable( cardSprite ) );
			_cardImageContainer.SetElement( cardImage );
			
			_contentGroup.AddElement( _cardImageContainer );
			
			// Skill card name (green color)
			var cardName = SkillCardHelper.GetSkillCardName( skillCard ) ?? "Unknown";
			_nameLabel = new Label( cardName, new LabelStyle {
				Font = Assets.PixelFont,
				FontColor = Color.Green,
				FontScale = 2f
			} );
			_nameLabel.SetAlignment( Align.Center );
			_contentGroup.AddElement( _nameLabel );
			
			// Skill card description (white color)
			var cardDesc = SkillCardHelper.GetSkillCardDescription( skillCard ) ?? "";
			_descriptionLabel = new Label( cardDesc, new LabelStyle {
				Font = Assets.PixelFont,
				FontColor = Color.White,
				FontScale = 1.0f
			} );
			_descriptionLabel.SetAlignment( Align.Center );
			_descriptionLabel.SetWrap( true );
			_descriptionLabel.SetWidth( 150f );
			_contentGroup.AddElement( _descriptionLabel );
			
			// Set the content group as the element of this container
			// Add padding to make space for the border
			SetElement( _contentGroup );

			var sidePadding = 20f;
			SetPad( sidePadding, sidePadding, sidePadding, sidePadding ); // Add padding on all sides for border visibility
		}
		
		public void SetSelected( bool selected ) {
			_isSelected = selected;
			
			if ( !selected ) {
				// Hide border by setting transparent background
				SetBackground( new PrimitiveDrawable( Color.Transparent ) );
			}
		}
		
		/// <summary>
		/// Update breathing animation for selected card border
		/// Uses a slow sine wave for smooth breathing effect
		/// </summary>
		public void UpdateBreathingAnimation( float time ) {
			if ( !_isSelected ) return;
			
			// Breathing effect: slow sine wave (2 second cycle)
			// Alpha oscillates between 180 and 255
			var breathingPhase = ( float )Math.Sin( time * Math.PI ); // -1 to 1
			var alpha = ( byte )( 217 + breathingPhase * 38 ); // 179 to 255
			
			// Update border color with breathing alpha
			// Set as Container's background to surround entire CardButton
			_borderDrawable.Color = new Color( 0, 255, 255, alpha ); // Cyan with varying alpha
			SetBackground( _borderDrawable );
		}
		
		public override Element Hit( Vector2 point ) {
			var hit = base.Hit( point );
			if ( hit != null ) {
				OnClicked?.Invoke( this );
				return this;
			}
			return null;
		}
	}
}
