namespace SpotlightGameJam2025;

[AttributeUsage( AttributeTargets.Property | AttributeTargets.Parameter )]
public class RefValueAttribute : Attribute {

	public Type Type { get; private set; }

	public RefValueAttribute( Type type ) {
		Type = type;
	}
	
}
