using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _pool = new Stack<T>();
    private readonly HashSet<T> _inactive = new HashSet<T>();
    private int _countAll;

    public int CountInactive => _pool.Count;
    public int CountAll => _countAll;

    public T Get()
    {
        T item;
        if (_pool.Count > 0)
        {
            item = _pool.Pop();
            _inactive.Remove(item);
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
        if (_inactive.Contains(item)) throw new InvalidOperationException();
        _pool.Push(item);
        _inactive.Add(item);
    }
}