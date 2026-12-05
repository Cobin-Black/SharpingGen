using System;
using System.Collections.Generic;

public class LruCache<TKey, TValue>
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> _map;
    private readonly LinkedList<KeyValuePair<TKey, TValue>> _list;

    public LruCache(int capacity)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        _capacity = capacity;
        _map = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>();
        _list = new LinkedList<KeyValuePair<TKey, TValue>>();
    }

    public int Count => _map.Count;

    public void Put(TKey key, TValue value)
    {
        if (_map.TryGetValue(key, out LinkedListNode<KeyValuePair<TKey, TValue>> node))
        {
            // Update the value and move to front
            node.Value = new KeyValuePair<TKey, TValue>(key, value);
            _list.Remove(node);
            _list.AddFirst(node);
        }
        else
        {
            // Insert new entry
            var newNode = new LinkedListNode<KeyValuePair<TKey, TValue>>(new KeyValuePair<TKey, TValue>(key, value));
            _list.AddFirst(newNode);
            _map[key] = newNode;

            if (_map.Count > _capacity)
            {
                // Evict least recently used (last in the list)
                var last = _list.Last;
                _list.RemoveLast();
                _map.Remove(last.Value.Key);
            }
        }
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (_map.TryGetValue(key, out LinkedListNode<KeyValuePair<TKey, TValue>> node))
        {
            value = node.Value.Value;
            // Move to front (recently used)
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