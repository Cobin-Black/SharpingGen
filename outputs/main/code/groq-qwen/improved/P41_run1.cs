using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<string> QuestOrder(Dictionary<string, List<string>> prerequisites)
    {
        if (prerequisites == null || prerequisites.Count == 0) return new List<string>();

        // Build the full set of quests and a stable list of prerequisites for each.
        var allQuests = new Dictionary<string, List<string>>();
        foreach (var kv in prerequisites)
        {
            var key = kv.Key;
            if (key == null) throw new ArgumentNullException(nameof(prerequisites));
            if (!allQuests.ContainsKey(key)) allQuests[key] = new List<string>();
            var prereqs = kv.Value ?? new List<string>();
            foreach (var p in prereqs)
            {
                if (p == null) throw new ArgumentNullException(nameof(prerequisites));
                if (!allQuests.ContainsKey(p)) allQuests[p] = new List<string>();
                allQuests[key].Add(p);
            }
        }

        // Kahn's algorithm with a min-heap keyed by ordinal string comparison.
        var inDegree = new Dictionary<string, int>();
        var dependents = new Dictionary<string, List<string>>();
        foreach (var kv in allQuests)
        {
            inDegree[kv.Key] = kv.Value.Count;
            dependents[kv.Key] = new List<string>();
        }
        foreach (var kv in allQuests)
        {
            foreach (var p in kv.Value)
            {
                dependents[p].Add(kv.Key);
            }
        }

        var available = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var kv in inDegree)
        {
            if (kv.Value == 0) available.Add(kv.Key);
        }

        var order = new List<string>();
        while (available.Count > 0)
        {
            var next = available.Min;
            available.Remove(next);
            order.Add(next);
            foreach (var dep in dependents[next])
            {
                inDegree[dep]--;
                if (inDegree[dep] == 0) available.Add(dep);
            }
        }

        if (order.Count != allQuests.Count) throw new InvalidOperationException("Cycle detected in prerequisites");

        return order;
    }
}