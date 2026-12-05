using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> _counts = new Dictionary<string, int>();

    public void Add(string itemId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        _counts[itemId] = _counts.TryGetValue(itemId, out int existing) ? existing + amount : amount;
    }

    public bool Remove(string itemId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (!_counts.TryGetValue(itemId, out int existing) || existing < amount)
            return false;   // insufficient: change nothing
        int remaining = existing - amount;
        if (remaining == 0)
            _counts.Remove(itemId);   // item no longer distinct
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