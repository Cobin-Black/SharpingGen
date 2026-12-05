using System;
using System.Collections.Generic;

public class LruCache<TKey, TValue>
{
    private readonly int _capacity;
    private readonly LinkedList<(TKey Key, TValue Value)> _list;
    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _map;

    public LruCache(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
        }

        _capacity = capacity;
        _list = new LinkedList<(TKey Key, TValue Value)>();
        _map = new Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>>();
    }

    public int Count => _map.Count;

    public void Put(TKey key, TValue value)
    {
        if (key is null) return;

        if (_map.TryGetValue(key, out var existingNode))
        {
            existingNode.Value = (key, value);
            _list.Remove(existingNode);
            _list.AddFirst(existingNode);
            return;
        }

        if (_map.Count >= _capacity)
        {
            var last = _list.Last;
            if (last != null)
            {
                _list.RemoveLast();
                _map.Remove(last.Value.Key);
            }
        }

        var newNode = _list.AddFirst((key, value));
        _map[key] = newNode;
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (key is null)
        {
            value = default!;
            return false;
        }

        if (_map.TryGetValue(key, out var node))
        {
            _list.Remove(node);
            _list.AddFirst(node);
            value = node.Value.Value;
            return true;
        }

        value = default!;
        return false;
    }
}