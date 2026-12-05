using System;
using System.Collections.Generic;

public class LruCache<TKey, TValue>
{
    private int _capacity;
    private Dictionary<TKey, LinkedListNode<(TKey, TValue)>> _map;
    private LinkedList<(TKey, TValue)> _list;
    private int _count;

    public LruCache(int capacity)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
        _map = new Dictionary<TKey, LinkedListNode<(TKey, TValue)>>();
        _list = new LinkedList<(TKey, TValue)>();
        _count = 0;
    }

    public int Count => _count;

    public void Put(TKey key, TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            // Update existing key
            node.Value = (key, value);
            // Move to front (most recently used)
            _list.Remove(node);
            _list.AddFirst(node);
            return;
        }

        // New key
        if (_count >= _capacity)
        {
            // Evict least recently used (last in the list)
            var lastNode = _list.Last;
            _list.RemoveLast();
            _map.Remove(lastNode.Value.Item1);
            _count--;
        }

        var newNode = new LinkedListNode<(TKey, TValue)>((key, value));
        _list.AddFirst(newNode);
        _map[key] = newNode;
        _count++;
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            value = node.Value.Item2;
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