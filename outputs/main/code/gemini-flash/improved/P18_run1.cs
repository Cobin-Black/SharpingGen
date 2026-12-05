using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> _items = new Dictionary<string, int>(StringComparer.Ordinal);

    public int TotalItems
    {
        get
        {
            long sum = 0;
            foreach (var count in _items.Values)
            {
                sum += count;
            }
            return (int)Math.Min(sum, int.MaxValue);
        }
    }

    public int DistinctItems => _items.Count;

    public void Add(string itemId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        if (itemId == null) return;

        _items.TryGetValue(itemId, out int current);
        _items[itemId] = current + amount;
    }

    public bool Remove(string itemId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        if (itemId == null) return false;

        if (!_items.TryGetValue(itemId, out int current) || current < amount)
        {
            return false;
        }

        if (current == amount)
        {
            _items.Remove(itemId);
        }
        else
        {
            _items[itemId] = current - amount;
        }

        return true;
    }

    public int GetCount(string itemId)
    {
        if (itemId == null) return 0;
        return _items.TryGetValue(itemId, out int count) ? count : 0;
    }
}