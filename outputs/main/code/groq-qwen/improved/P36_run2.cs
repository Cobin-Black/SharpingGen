using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _inactive = new Stack<T>();
    private int _countAll;

    public int CountInactive => _inactive.Count;
    public int CountAll => _countAll;

    public T Get()
    {
        T item;
        if (_inactive.Count > 0)
        {
            item = _inactive.Pop();   // most recently released first
        }
        else
        {
            item = new T();
            _countAll++;
        }
        return item;
    }

    public void Release(T item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        if (_inactive.Contains(item)) throw new InvalidOperationException();   // already inactive
        _inactive.Push(item);
    }
}