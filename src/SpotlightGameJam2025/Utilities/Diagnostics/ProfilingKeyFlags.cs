namespace Foster.Framework.Diagnostics;

[Flags]
public enum ProfilingKeyFlags
{
	/// <summary>
	/// Empty flag.
	/// </summary>
	None = 0,

	/// <summary>
	/// Output message to log right away.
	/// </summary>
	Log = 1
}
