using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _inactiveObjects = new Stack<T>();
    private int _totalCreated;

    public int CountInactive => _inactiveObjects.Count;
    public int CountAll => _totalCreated;

    public T Get()
    {
        if (_inactiveObjects.Count > 0)
        {
            return _inactiveObjects.Pop();
        }
        var obj = new T();
        _totalCreated++;
        return obj;
    }

    public void Release(T item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        // Check if the item is already in the pool (inactive)
        if (_inactiveObjects.Contains(item))
        {
            throw new InvalidOperationException("Object is already inactive in the pool.");
        }

        _inactiveObjects.Push(item);
    }
}