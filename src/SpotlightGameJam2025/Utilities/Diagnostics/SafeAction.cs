using System.Runtime.CompilerServices;


namespace Foster.Framework.Diagnostics;

public static class SafeAction
{
	// private static readonly Logger Log = GlobalLogger.GetLogger("SafeAction");

	public static ThreadStart Wrap(ThreadStart action, [CallerFilePath] string sourceFilePath = "", [CallerMemberName] string memberName = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		return () =>
		{
			try
			{
				action();
			}
			catch (ThreadAbortException)
			{
				// Ignore this exception
			}
			catch (Exception e)
			{
				Log.Error($"Unexpected exception\n{e.Message}\n{CallerInfo.Get(sourceFilePath, memberName, sourceLineNumber)}");
				throw;
			}
		};
	}

	public static ParameterizedThreadStart Wrap(ParameterizedThreadStart action, [CallerFilePath] string sourceFilePath = "", [CallerMemberName] string memberName = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		return obj =>
		{
			try
			{
				action(obj);
			}
			catch (ThreadAbortException)
			{
				// Ignore this exception
			}
			catch (Exception e)
			{
				Log.Error($"Unexpected exception\n{e.Message}\n{CallerInfo.Get(sourceFilePath, memberName, sourceLineNumber)}");
				throw;
			}
		};
	}
}
