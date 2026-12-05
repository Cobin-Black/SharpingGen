using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _inactive = new Stack<T>();
    private readonly HashSet<T> _tracked = new HashSet<T>();
    private int _created;

    public int CountInactive => _inactive.Count;
    public int CountAll => _created;

    public T Get()
    {
        T item;
        if (_inactive.Count > 0)
        {
            item = _inactive.Pop();   // most recently released first (LIFO)
            _tracked.Remove(item);
        }
        else
        {
            item = new T();
            _created++;
        }
        return item;
    }

    public void Release(T item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        if (!_tracked.Contains(item)) throw new InvalidOperationException("Object is not active (already inactive or not from this pool).");
        _tracked.Remove(item);
        _inactive.Push(item);
    }
}