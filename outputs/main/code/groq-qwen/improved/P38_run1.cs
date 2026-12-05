using System;
using System.Collections.Generic;

public class LruCache<TKey, TValue>
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, LinkedListNode<(TKey key, TValue value)>> _map;
    private readonly LinkedList<(TKey key, TValue value)> _list;

    public LruCache(int capacity)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
        _map = new Dictionary<TKey, LinkedListNode<(TKey key, TValue value)>>();
        _list = new LinkedList<(TKey key, TValue value)>();
    }

    public int Count => _map.Count;

    public void Put(TKey key, TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            node.Value = (key, value);
            _list.Remove(node);
            _list.AddLast(node);
        }
        else
        {
            var newNode = new LinkedListNode<(TKey key, TValue value)>((key, value));
            _list.AddLast(newNode);
            _map[key] = newNode;

            if (_map.Count > _capacity)
            {
                var lru = _list.First;
                _list.RemoveFirst();
                _map.Remove(lru.Value.key);
            }
        }
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            value = node.Value.value;
            _list.Remove(node);
            _list.AddLast(node);
            return true;
        }
        value = default;
        return false;
    }
}