using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _pool = new Stack<T>();
    private readonly HashSet<T> _inactiveSet = new HashSet<T>();

    public int CountInactive => _pool.Count;
    public int CountAll { get; private set; }

    public T Get()
    {
        if (_pool.Count > 0)
        {
            T item = _pool.Pop();
            _inactiveSet.Remove(item);
            return item;
        }

        CountAll++;
        return new T();
    }

    public void Release(T item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (!_inactiveSet.Add(item))
        {
            throw new InvalidOperationException("The object is already inactive in the pool.");
        }

        _pool.Push(item);
    }
}