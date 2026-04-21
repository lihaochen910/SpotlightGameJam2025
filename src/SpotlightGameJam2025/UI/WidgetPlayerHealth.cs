using System.Numerics;
using Foster.Framework;
using Nez;
using Nez.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025.UI;

public class WidgetPlayerHealth : Group {

	public Vector2 BarSize { get; set; }

	public float CurrentHealth;
	public float MaxHealth;

	public Label Label => _label;
	private Label _label;

	private PrimitiveDrawable _healthForeground;
	private PrimitiveDrawable _healthBackground;

	public WidgetPlayerHealth() {
		BarSize = new Vector2( 100f, 10f );
		
		_label = new Label( "0/0" );
		_label.SetPosition( 0f, -7.5f );
		_healthForeground = new PrimitiveDrawable( Color.Green );
		_healthBackground = new PrimitiveDrawable( Color.White );
		_healthBackground.UseFilledRect = false;

		AddElement( _label );
	}

	public override void Draw( Batcher batcher, float parentAlpha ) {
		base.Draw( batcher, parentAlpha );

		_healthBackground.Draw(batcher, x - 1, y - 1, width + 2, height + 2, ColorExt.Create(color, (int)(color.A * parentAlpha)));
		if ( MaxHealth != 0 ) {
			_healthForeground.Draw(batcher, x, y, width * Mathf.Clamp01( CurrentHealth / MaxHealth ), height, ColorExt.Create(color, (int)(color.A * parentAlpha)));
		}
	}

	internal override void SetStage( Stage stage ) {
		base.SetStage( stage );
		
		SetSize( BarSize.X, BarSize.Y );
		SetPosition( 0, stage.GetHeight() - BarSize.Y );
	}

}
