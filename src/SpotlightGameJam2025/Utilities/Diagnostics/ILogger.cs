namespace Foster.Framework.Diagnostics;

/// <summary>
/// Interface for logging.
/// </summary>
public interface ILogger
{
	/// <summary>
	/// Gets the module this logger refers to.
	/// </summary>
	/// <value>The module.</value>
	string? Module { get; }

	/// <summary>
	/// Logs the specified log message.
	/// </summary>
	/// <param name="logMessage">The log message.</param>
	void Log(ILogMessage logMessage);
}
