using System;
using System.Collections.Generic;

public class LruCache<TKey, TValue>
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, LinkedListNode<(TKey key, TValue value)>> _map;
    private readonly LinkedList<(TKey key, TValue value)> _order; // front = MRU, back = LRU

    public LruCache(int capacity)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
        _map = new Dictionary<TKey, LinkedListNode<(TKey key, TValue value)>>();
        _order = new LinkedList<(TKey key, TValue value)>();
    }

    public int Count => _map.Count;

    public void Put(TKey key, TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            // Update value and move to front (MRU)
            node.Value = (key, value);
            _order.Remove(node);
            _order.AddFirst(node);
            return;
        }

        // New key: evict LRU if at capacity
        if (Count >= _capacity)
        {
            var lru = _order.Last;
            _order.RemoveLast();
            _map.Remove(lru.Value.key);
        }

        var newNode = new LinkedListNode<(TKey key, TValue value)>((key, value));
        _order.AddFirst(newNode);
        _map[key] = newNode;
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            value = node.Value.value;
            // Move to front (MRU)
            _order.Remove(node);
            _order.AddFirst(node);
            return true;
        }
        value = default;
        return false;
    }
}