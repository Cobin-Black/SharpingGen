using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> _counts = new Dictionary<string, int>();

    public void Add(string itemId, int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
        
        if (_counts.TryGetValue(itemId, out int current))
        {
            _counts[itemId] = current + amount;
        }
        else
        {
            _counts[itemId] = amount;
        }
    }

    public bool Remove(string itemId, int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
        
        if (!_counts.TryGetValue(itemId, out int current) || current < amount)
        {
            return false;
        }
        
        int newCount = current - amount;
        if (newCount == 0)
        {
            _counts.Remove(itemId);
        }
        else
        {
            _counts[itemId] = newCount;
        }
        
        return true;
    }

    public int GetCount(string itemId)
    {
        if (_counts.TryGetValue(itemId, out int count))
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
            foreach (int count in _counts.Values)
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
            return _counts.Count;
        }
    }
}