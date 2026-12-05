using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> _items;

    public Inventory()
    {
        _items = new Dictionary<string, int>();
    }

    public void Add(string itemId, int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        if (_items.ContainsKey(itemId))
        {
            _items[itemId] += amount;
        }
        else
        {
            _items[itemId] = amount;
        }
    }

    public bool Remove(string itemId, int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        if (!_items.ContainsKey(itemId))
            return false;

        if (_items[itemId] < amount)
            return false;

        _items[itemId] -= amount;

        if (_items[itemId] == 0)
        {
            _items.Remove(itemId);
        }

        return true;
    }

    public int GetCount(string itemId)
    {
        if (_items.ContainsKey(itemId))
            return _items[itemId];
        return 0;
    }

    public int TotalItems
    {
        get
        {
            int total = 0;
            foreach (var count in _items.Values)
            {
                total += count;
            }
            return total;
        }
    }

    public int DistinctItems
    {
        get
        {
            return _items.Count;
        }
    }
}