namespace Foster.Framework;

/// <summary>
/// Base class for a <see cref="IDisposable"/> interface.
/// </summary>
// [DataContract]
public abstract class DisposeBase : IDisposable, IReferencable
{
	private int counter = 1;

	public void Dispose()
	{
		if (!IsDisposed)
		{
			(this as IReferencable).Release();
		}
	}

	/// <summary>
	/// Has the component been disposed or not yet.
	/// </summary>
	public bool IsDisposed { get; private set; }

	/// <summary>
	/// Disposes of object resources.
	/// </summary>
	protected virtual void Destroy()
	{
	}

	/// <inheritdoc/>
	int IReferencable.ReferenceCount => counter;

	/// <inheritdoc/>
	int IReferencable.AddReference()
	{
		OnAddReference();

		var newCounter = Interlocked.Increment(ref counter);
		if (newCounter <= 1) throw new InvalidOperationException("Cannot add a reference for an object already released. AddReference/Release pair must match.");
		return newCounter;
	}

	/// <inheritdoc/>
	int IReferencable.Release()
	{
		OnReleaseReference();

		var newCounter = Interlocked.Decrement(ref counter);
		if (newCounter == 0)
		{
			Destroy();
			IsDisposed = true;
		}
		else if (newCounter < 0)
		{
			throw new InvalidOperationException("Cannot release an object that doesn't have active reference. AddReference/Release pair must match.");
		}
		return newCounter;
	}

	protected virtual void OnAddReference()
	{
	}

	protected virtual void OnReleaseReference()
	{
	}
}
