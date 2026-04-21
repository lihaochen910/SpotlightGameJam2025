namespace Foster.Framework.Diagnostics;

/// <summary>
/// Configuration for <see cref="GlobalLogger"/>.
/// </summary>
// [DataContract("GlobalLoggerConfig")]
public class LoggerConfig
{
	/// <summary>
	/// Gets or sets the minimum level to allow logging.
	/// </summary>
	/// <value>The level.</value>
	public LogMessageType Level { get; set; }
}
