using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _inactivePool = new Stack<T>();
    private int _totalCreated;

    public int CountInactive => _inactivePool.Count;

    public int CountAll => _totalCreated;

    public T Get()
    {
        if (_inactivePool.Count > 0)
        {
            return _inactivePool.Pop();
        }
        else
        {
            _totalCreated++;
            return new T();
        }
    }

    public void Release(T item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        // Check if the item is already in the pool (inactive)
        // We need to track which objects are currently in the pool to detect double-release.
        // We can use a HashSet<T> to track items that are currently inactive in the pool.
        // But we need to be careful: the same reference could be released twice.
        // Let's maintain a set of items that are currently in the pool.
        
        // Actually, let's rethink. We need to track which objects are currently in the inactive pool.
        // We'll use a HashSet<T> for this purpose.
        // But the class signature doesn't include a HashSet field. Let me add it as a private field.
        
        // Wait, I need to restructure. Let me add a HashSet to track items in the pool.
        
        throw new NotImplementedException();
    }
}