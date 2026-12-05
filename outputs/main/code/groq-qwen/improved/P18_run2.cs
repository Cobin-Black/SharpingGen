using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> _counts = new Dictionary<string, int>();

    public void Add(string itemId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        _counts.TryGetValue(itemId, out int current);
        _counts[itemId] = current + amount;
    }

    public bool Remove(string itemId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (!_counts.TryGetValue(itemId, out int current) || current < amount)
            return false;
        int remaining = current - amount;
        if (remaining == 0)
            _counts.Remove(itemId);
        else
            _counts[itemId] = remaining;
        return true;
    }

    public int GetCount(string itemId)
    {
        return _counts.TryGetValue(itemId, out int c) ? c : 0;
    }

    public int TotalItems
    {
        get
        {
            int total = 0;
            foreach (int c in _counts.Values) total += c;
            return total;
        }
    }

    public int DistinctItems => _counts.Count;
}