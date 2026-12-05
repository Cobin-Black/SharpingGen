using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> _items = new Dictionary<string, int>();

    public void Add(string itemId, int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0.");
        }

        if (_items.TryGetValue(itemId, out int current))
        {
            _items[itemId] = current + amount;
        }
        else
        {
            _items[itemId] = amount;
        }
    }

    public bool Remove(string itemId, int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0.");
        }

        if (!_items.TryGetValue(itemId, out int current))
        {
            return false;
        }

        if (current < amount)
        {
            return false;
        }

        int remaining = current - amount;
        if (remaining == 0)
        {
            _items.Remove(itemId);
        }
        else
        {
            _items[itemId] = remaining;
        }

        return true;
    }

    public int GetCount(string itemId)
    {
        if (_items.TryGetValue(itemId, out int count))
        {
            return count;
        }
        return 0;
    }

    public int TotalItems
    {
        get
        {
            int total = 0;
            foreach (int count in _items.Values)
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