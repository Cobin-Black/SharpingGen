using System;
using System.Collections.Generic;

public class LruCache<TKey, TValue>
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, LinkedListNode<CacheItem>> _map;
    private readonly LinkedList<CacheItem> _list;

    public LruCache(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than or equal to 1.");
        }

        _capacity = capacity;
        _map = new Dictionary<TKey, LinkedListNode<CacheItem>>();
        _list = new LinkedList<CacheItem>();
    }

    public int Count => _map.Count;

    public void Put(TKey key, TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            // Key exists: update value and move node to MRU position (head)
            node.Value.Value = value;
            _list.Remove(node);
            _list.AddFirst(node);
        }
        else
        {
            // Evict the least recently used item (tail) if capacity is reached
            if (_map.Count >= _capacity)
            {
                var lruNode = _list.Last;
                if (lruNode != null)
                {
                    _map.Remove(lruNode.Value.Key);
                    _list.RemoveLast();
                }
            }

            // Insert new item at the MRU position (head)
            var newItem = new CacheItem(key, value);
            var newNode = new LinkedListNode<CacheItem>(newItem);
            _list.AddFirst(newNode);
            _map[key] = newNode;
        }
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            // Move accessed node to MRU position (head)
            _list.Remove(node);
            _list.AddFirst(node);

            value = node.Value.Value;
            return true;
        }

        value = default!;
        return false;
    }

    private class CacheItem
    {
        public TKey Key { get; }
        public TValue Value { get; set; }

        public CacheItem(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
}