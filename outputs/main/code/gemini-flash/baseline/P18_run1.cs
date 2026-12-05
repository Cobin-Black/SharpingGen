using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> _items = new Dictionary<string, int>(StringComparer.Ordinal);
    private int _totalItems;

    public void Add(string itemId, int amount)
    {
        ArgumentNullException.ThrowIfNull(itemId);
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        _items.TryGetValue(itemId, out int currentCount);
        _items[itemId] = currentCount + amount;
        _totalItems += amount;
    }

    public bool Remove(string itemId, int amount)
    {
        ArgumentNullException.ThrowIfNull(itemId);
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        if (!_items.TryGetValue(itemId, out int currentCount) || currentCount < amount)
        {
            return false;
        }

        int newCount = currentCount - amount;
        if (newCount == 0)
        {
            _items.Remove(itemId);
        }
        else
        {
            _items[itemId] = newCount;
        }

        _totalItems -= amount;
        return true;
    }

    public int GetCount(string itemId)
    {
        ArgumentNullException.ThrowIfNull(itemId);
        return _items.TryGetValue(itemId, out int count) ? count : 0;
    }

    public int TotalItems => _totalItems;

    public int DistinctItems => _items.Count;
}