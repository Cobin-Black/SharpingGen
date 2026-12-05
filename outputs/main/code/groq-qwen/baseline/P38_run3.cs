using System;
using System.Collections.Generic;

public class LruCache<TKey, TValue>
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, LinkedListNode<CacheEntry>> _map;
    private readonly LinkedList<CacheEntry> _list;

    private class CacheEntry
    {
        public TKey Key;
        public TValue Value;
        public CacheEntry(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    public LruCache(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }
        _capacity = capacity;
        _map = new Dictionary<TKey, LinkedListNode<CacheEntry>>();
        _list = new LinkedList<CacheEntry>();
    }

    public int Count => _map.Count;

    public void Put(TKey key, TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            // Update existing entry
            node.Value.Value = value;
            // Move to front (most recently used)
            _list.Remove(node);
            _list.AddFirst(node);
        }
        else
        {
            // Insert new entry
            var entry = new CacheEntry(key, value);
            var newNode = _list.AddFirst(entry);
            _map[key] = newNode;

            // Evict if over capacity
            if (_map.Count > _capacity)
            {
                var last = _list.Last;
                _list.RemoveLast();
                _map.Remove(last.Value.Key);
            }
        }
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            value = node.Value.Value;
            // Move to front (most recently used)
            _list.Remove(node);
            _list.AddFirst(node);
            return true;
        }
        else
        {
            value = default;
            return false;
        }
    }
}