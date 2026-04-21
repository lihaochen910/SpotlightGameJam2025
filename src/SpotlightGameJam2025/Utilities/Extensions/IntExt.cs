namespace SpotlightGameJam2025.Utilities;

public static class IntExt {

	public static T? TryGetRef< T >( this int value ) where T : class {
		if ( RefValueStorage< T >.IsIDValid( value ) ) {
			return RefValueStorage< T >.GetValue( value );
		}

		return null;
	}

	public static T GetRef< T >( this int value ) where T : class {
		return RefValueStorage< T >.GetValue( value );
	}
	
}
