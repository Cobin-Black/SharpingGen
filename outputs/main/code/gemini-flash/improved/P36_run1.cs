using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _inactiveStack = new Stack<T>();
    private readonly HashSet<T> _inactiveSet = new HashSet<T>();
    private int _countAll;

    public int CountInactive => _inactiveStack.Count;
    public int CountAll => _countAll;

    public T Get()
    {
        if (_inactiveStack.Count > 0)
        {
            T item = _inactiveStack.Pop();
            _inactiveSet.Remove(item);
            return item;
        }

        _countAll++;
        return new T();
    }

    public void Release(T item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        if (!_inactiveSet.Add(item))
        {
            throw new InvalidOperationException("Item is already inactive in the pool.");
        }
        _inactiveStack.Push(item);
    }
}