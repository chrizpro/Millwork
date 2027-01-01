using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Utilities;

namespace Millwork.Controls;

/// <summary>
/// A list a control starts out with and an application can replace with one of its own, usually from a view model.
/// It is listened to weakly, so a view model that outlives the control does not keep the control alive.
/// </summary>
internal sealed class OwnedList<T>(Action changed, bool watchItems = false) : IWeakEventSubscriber<NotifyCollectionChangedEventArgs>, IWeakEventSubscriber<AvaloniaPropertyChangedEventArgs>
{
    private readonly List<AvaloniaObject> _watched = [];
    private IList<T> _items = [];

    /// <summary>The list in use: the application's, or an empty one that belongs to the control.</summary>
    public IList<T> Items => _items;

    /// <summary>Gives the control its own empty list to start with.</summary>
    public OwnedList<T> Start() { _items = new AvaloniaList<T>(); Listen(); return this; }

    /// <summary>Uses another list. Null goes back to an empty one. Returns false when it is the same list.</summary>
    public bool Use(IList<T>? items)
    {
        if (ReferenceEquals(items, _items)) return false;
        if (_items is INotifyCollectionChanged old) WeakEvents.CollectionChanged.Unsubscribe(old, this);
        _items = items ?? new AvaloniaList<T>();
        Listen();
        changed();
        return true;
    }

    /// <summary>Call this after the control itself has edited the list: a plain List&lt;T&gt; does not say that it changed.</summary>
    public void Edited() { if (_items is not INotifyCollectionChanged) changed(); }

    void IWeakEventSubscriber<NotifyCollectionChangedEventArgs>.OnEvent(object? sender, WeakEvent ev, NotifyCollectionChangedEventArgs e) { Watch(); changed(); }
    void IWeakEventSubscriber<AvaloniaPropertyChangedEventArgs>.OnEvent(object? sender, WeakEvent ev, AvaloniaPropertyChangedEventArgs e) => changed();

    private void Listen()
    {
        if (_items is INotifyCollectionChanged now) WeakEvents.CollectionChanged.Subscribe(now, this);
        Watch();
    }

    private void Watch()
    {
        if (!watchItems) return;
        foreach (var item in _watched) WeakEvents.AvaloniaPropertyChanged.Unsubscribe(item, this);
        _watched.Clear(); _watched.AddRange(_items.OfType<AvaloniaObject>().Distinct());
        foreach (var item in _watched) WeakEvents.AvaloniaPropertyChanged.Subscribe(item, this);
    }
}
