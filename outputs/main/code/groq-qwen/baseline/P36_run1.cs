using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _inactivePool = new Stack<T>();
    private readonly HashSet<T> _inactiveSet = new HashSet<T>();
    private int _totalCount;

    public int CountInactive => _inactivePool.Count;

    public int CountAll => _totalCount;

    public T Get()
    {
        if (_inactivePool.Count > 0)
        {
            var item = _inactivePool.Pop();
            _inactiveSet.Remove(item);
            return item;
        }
        else
        {
            var item = new T();
            _totalCount++;
            return item;
        }
    }

    public void Release(T item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (_inactiveSet.Contains(item))
        {
            throw new InvalidOperationException("Object is already inactive in the pool.");
        }

        _inactivePool.Push(item);
        _inactiveSet.Add(item);
    }
}