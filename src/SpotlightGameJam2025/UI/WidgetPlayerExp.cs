using Foster.Framework;
using Nez;
using Nez.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025.UI;

public class WidgetPlayerExp : Group {

	public float BarHeight { get; set; }

	public float CurrentExp;
	public float RequiredExp;

	public Label Label => _labelExp;
	private Label _labelExp;

	private PrimitiveDrawable _expForeground;
	private PrimitiveDrawable _expBackground;

	public WidgetPlayerExp() {
		BarHeight = 5f;
		
		_labelExp = new Label( "0/0" );
		_labelExp.SetPosition( 0f, -7.5f );
		_expForeground = new PrimitiveDrawable( Color.Cyan );
		_expBackground = new PrimitiveDrawable( Color.Black );

		AddElement( _labelExp );
	}

	public override void Draw( Batcher batcher, float parentAlpha ) {
		base.Draw( batcher, parentAlpha );

		_expBackground.Draw(batcher, x, y, width, height, ColorExt.Create(color, (int)(color.A * parentAlpha)));
		if ( RequiredExp != 0 ) {
			var drawWidth = Mathf.Clamp( width * Mathf.Clamp01( CurrentExp / RequiredExp ), 3f, width );
			_expForeground.Draw(batcher, x, y, drawWidth, height, ColorExt.Create(color, (int)(color.A * parentAlpha)));
		}
	}

	internal override void SetStage( Stage stage ) {
		base.SetStage( stage );
		
		SetSize( stage.GetWidth(), BarHeight );
		SetPosition( 0, stage.GetHeight() - BarHeight );
	}

}
