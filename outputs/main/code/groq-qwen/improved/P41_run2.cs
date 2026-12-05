using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<string> QuestOrder(Dictionary<string, List<string>> prerequisites)
    {
        if (prerequisites == null || prerequisites.Count == 0) return new List<string>();

        // Collect all quest names (keys and any names appearing in prerequisite lists).
        var allQuests = new HashSet<string>();
        foreach (var kvp in prerequisites)
        {
            allQuests.Add(kvp.Key);
            if (kvp.Value != null)
                foreach (var p in kvp.Value) allQuests.Add(p);
        }

        // inDegree[q] = number of prerequisites of q.
        // dependents[pre] = list of quests that depend on pre.
        var inDegree = new Dictionary<string, int>();
        var dependents = new Dictionary<string, List<string>>();
        foreach (var q in allQuests)
        {
            inDegree[q] = 0;
            dependents[q] = new List<string>();
        }
        foreach (var kvp in prerequisites)
        {
            if (kvp.Value == null) continue;
            foreach (var pre in kvp.Value)
            {
                inDegree[kvp.Key]++;
                dependents[pre].Add(kvp.Key);
            }
        }

        // Ready set: quests with no remaining prerequisites, kept in ordinal order.
        var ready = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var q in allQuests)
            if (inDegree[q] == 0) ready.Add(q);

        var order = new List<string>();
        while (ready.Count > 0)
        {
            // Take the alphabetically-first available quest.
            string next = ready.Min();
            ready.Remove(next);
            order.Add(next);
            foreach (var dep in dependents[next])
            {
                inDegree[dep]--;
                if (inDegree[dep] == 0) ready.Add(dep);
            }
        }

        if (order.Count != allQuests.Count) throw new InvalidOperationException("Cycle detected");
        return order;
    }
}