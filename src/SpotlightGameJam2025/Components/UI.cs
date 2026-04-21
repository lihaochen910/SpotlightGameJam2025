using Nez.UI;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025.Components;

public record struct UICanvas( int StageId );

public record struct UIElement( int Id, bool Visible = true ) {

	public Element? TryGet() {
		return Id.TryGetRef< Element >();
	}
	
}


public enum EUILayer {
	TopLayer,
	Overlay,
	HUD,
	WorldUI,
	Menu
}

public record struct UILayer( EUILayer Value );
