using System.Collections.Specialized;


namespace Foster.Framework.Collections;

public interface ITrackingCollectionChanged
{
	/// <summary>
	/// Occurs when [collection changed].
	/// </summary>
	/// Called as is when adding an item, and in reverse-order when removing an item.
	event EventHandler<TrackingCollectionChangedEventArgs> CollectionChanged;
}


/// <summary>
/// Represents a collection that generates events when items get added or removed.
/// </summary>
/// <typeparam name="T">The type of elements in the collection.</typeparam>
// [DataSerializer(typeof(ListAllSerializer<,>), Mode = DataSerializerGenericMode.TypeAndGenericArguments)]
public class TrackingCollection<T> : FastCollection<T>, ITrackingCollectionChanged
{
    private EventHandler<TrackingCollectionChangedEventArgs>? itemAdded;
    private EventHandler<TrackingCollectionChangedEventArgs>? itemRemoved;

    /// <inheritdoc/>
    public event EventHandler<TrackingCollectionChangedEventArgs> CollectionChanged
    {
        add
        {
            // We keep a list in reverse order for removal, so that we can easily have multiple handlers depending on each others
            itemAdded = (EventHandler<TrackingCollectionChangedEventArgs>)Delegate.Combine(itemAdded, value);
            itemRemoved = (EventHandler<TrackingCollectionChangedEventArgs>)Delegate.Combine(value, itemRemoved);
        }
        remove
        {
            itemAdded = (EventHandler<TrackingCollectionChangedEventArgs>?)Delegate.Remove(itemAdded, value);
            itemRemoved = (EventHandler<TrackingCollectionChangedEventArgs>?)Delegate.Remove(itemRemoved, value);
        }
    }

    /// <inheritdoc/>
    protected override void InsertItem(int index, T item)
    {
        base.InsertItem(index, item);
        itemAdded?.Invoke(this, new TrackingCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, null, index, true));
    }

    /// <inheritdoc/>
    protected override void RemoveItem(int index)
    {
        itemRemoved?.Invoke(this, new TrackingCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, this[index], null, index, true));
        base.RemoveItem(index);
    }

    /// <inheritdoc/>
    protected override void ClearItems()
    {
        ClearItemsEvents();
        base.ClearItems();
    }

    protected void ClearItemsEvents()
    {
        // Note: Changing CollectionChanged is not thread-safe
        var collectionChanged = itemRemoved;
        if (collectionChanged != null)
        {
            for (var i = Count - 1; i >= 0; --i)
                collectionChanged(this, new TrackingCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, this[i], null, i, true));
        }
    }

    /// <inheritdoc/>
    protected override void SetItem(int index, T item)
    {
        // Note: Changing CollectionChanged is not thread-safe
        var collectionChangedRemoved = itemRemoved;

        object? oldItem = collectionChangedRemoved != null ? this[index] : null;
        collectionChangedRemoved?.Invoke(this, new TrackingCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, oldItem, null, index, false));

        base.SetItem(index, item);

        itemAdded?.Invoke(this, new TrackingCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, oldItem, index, false));
    }
}


public class TrackingCollectionChangedEventArgs : EventArgs
{
	public TrackingCollectionChangedEventArgs(NotifyCollectionChangedAction action, object? item, object? oldItem, int index, bool collectionChanged)
	{
		Action = action;
		Item = item;
		OldItem = oldItem;
		Key = null;
		Index = index;
		CollectionChanged = collectionChanged;
	}

	public TrackingCollectionChangedEventArgs(NotifyCollectionChangedAction action, object key, object? item, object? oldItem, bool collectionChanged)
	{
		Action = action;
		Item = item;
		OldItem = oldItem;
		Key = key;
		Index = -1;
		CollectionChanged = collectionChanged;
	}

	/// <summary>
	/// Gets the type of action performed.
	/// Allowed values are <see cref="NotifyCollectionChangedAction.Add"/> and <see cref="NotifyCollectionChangedAction.Remove"/>.
	/// </summary>
	public NotifyCollectionChangedAction Action { get; }

	/// <summary>
	/// Gets the added or removed item (if dictionary, value only).
	/// </summary>
	public object? Item { get; }

	/// <summary>
	/// Gets the previous value. Only valid if <see cref="Action"/> is <see cref="NotifyCollectionChangedAction.Add"/> and <see cref="NotifyCollectionChangedAction.Remove"/>
	/// </summary>
	public object? OldItem { get; }

	/// <summary>Gets the added or removed key (if dictionary).</summary>
	public object? Key { get; }

	/// <summary>
	/// Gets the index in the collection (if applicable).
	/// </summary>
	public int Index { get; }

	/// <summary>
	/// Gets a value indicating whether [collection changed (not a replacement but real insertion/removal)].
	/// </summary>
	/// <value>
	///   <c>true</c> if [collection changed]; otherwise, <c>false</c>.
	/// </value>
	public bool CollectionChanged { get; }
}
