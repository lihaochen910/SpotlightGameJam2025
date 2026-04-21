namespace SpotlightGameJam2025.AI
{
	public interface IAction<T>
	{
		void Execute(T context);

		/// <summary>
		/// Called once when this action becomes the selected action (action enters)
		/// </summary>
		virtual void BeginExecute(T context) {}
		
		/// <summary>
		/// Called once when this action is no longer the selected action (action exits)
		/// </summary>
		virtual void EndExecute(T context) {}
	}
}