using Foster.Framework;
using MoonTools.ECS;
using Nez;
using Nez.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025.UI;

public class WidgetActorHealth : Group {

	public Label Label => _labelHealth;
	private Label _labelHealth;
	
	public float CurrentHealth;
	public float MaxHealth;
	
	private PrimitiveDrawable _healthForeground;

	public WidgetActorHealth() {
		_labelHealth = new Label( "0/0" );
		_healthForeground = new PrimitiveDrawable( Color.Green );
		
		AddElement( _labelHealth );
		_labelHealth.SetPosition( 0, -7f );
	}
	
	public override void Draw( Batcher batcher, float parentAlpha ) {
		base.Draw( batcher, parentAlpha );

		var drawWidth = width * Mathf.Clamp01( CurrentHealth / MaxHealth );
		if ( CurrentHealth < 0 ) {
			drawWidth = 2f;
			_healthForeground.Color = Color.Red;
		}
		else {
			_healthForeground.Color = Color.Green;
		}
		
		_healthForeground.Draw(batcher, x, y, drawWidth, height, ColorExt.Create(color, (int)(color.A * parentAlpha)));
	}

	internal override void SetStage( Stage stage ) {
		base.SetStage( stage );
		
		SetSize( 40f, 3f );
	}

}
