using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> _items = new Dictionary<string, int>();

    public void Add(string itemId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        _items[itemId] = (!_items.ContainsKey(itemId) ? 0 : _items[itemId]) + amount;
    }

    public bool Remove(string itemId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (!_items.TryGetValue(itemId, out int current) || current < amount) return false;
        current -= amount;
        if (current == 0) _items.Remove(itemId);
        else _items[itemId] = current;
        return true;
    }

    public int GetCount(string itemId)
    {
        return _items.TryGetValue(itemId, out int c) ? c : 0;
    }

    public int TotalItems
    {
        get
        {
            long total = 0;
            foreach (int c in _items.Values) total += c;
            return (int)total;
        }
    }

    public int DistinctItems => _items.Count;
}