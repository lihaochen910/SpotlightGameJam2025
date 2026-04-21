using Foster.Framework;


namespace SpotlightGameJam2025.Utilities;

public static class ControllerStateExt {

	public static bool AnyPressed( this ControllerState controllerState ) {
		for ( var i = 0; i < (int)Buttons.Right + 1; i++ ) {
			if ( controllerState.Pressed( i ) ) {
				return true;
			}
		}

		return false;
	}
	
}
