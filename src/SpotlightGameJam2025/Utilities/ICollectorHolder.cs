namespace Foster.Framework;

/// <summary>
/// Interface ICollectorHolder for an instance that can collect other instance.
/// </summary>
public interface ICollectorHolder
{
	/// <summary>
	/// Gets the collector.
	/// </summary>
	/// <value>The collector.</value>
	ObjectCollector Collector { get; }
}
