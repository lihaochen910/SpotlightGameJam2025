namespace Foster.Framework;

/// <summary>
/// Base interface for all components.
/// </summary>
public interface IComponent : IReferencable
{
	/// <summary>
	/// Gets the name of this component.
	/// </summary>
	/// <value>The name.</value>
	string Name { get; }
}
