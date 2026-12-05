using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> QuestOrder(Dictionary<string, List<string>> prerequisites)
    {
        if (prerequisites == null || prerequisites.Count == 0)
        {
            return new List<string>();
        }

        var allQuests = new HashSet<string>(StringComparer.Ordinal);
        foreach (var kvp in prerequisites)
        {
            if (kvp.Key != null)
            {
                allQuests.Add(kvp.Key);
            }
            if (kvp.Value != null)
            {
                foreach (var prereq in kvp.Value)
                {
                    if (prereq != null)
                    {
                        allQuests.Add(prereq);
                    }
                }
            }
        }

        if (allQuests.Count == 0)
        {
            return new List<string>();
        }

        var inDegree = new Dictionary<string, int>(StringComparer.Ordinal);
        var dependents = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        foreach (var quest in allQuests)
        {
            inDegree[quest] = 0;
            dependents[quest] = new List<string>();
        }

        foreach (var kvp in prerequisites)
        {
            string quest = kvp.Key;
            if (quest == null || kvp.Value == null) continue;

            var uniquePrereqs = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in kvp.Value)
            {
                if (p != null)
                {
                    uniquePrereqs.Add(p);
                }
            }

            foreach (var p in uniquePrereqs)
            {
                dependents[p].Add(quest);
                inDegree[quest]++;
            }
        }

        var pq = new PriorityQueue<string, string>(StringComparer.Ordinal);
        foreach (var quest in allQuests)
        {
            if (inDegree[quest] == 0)
            {
                pq.Enqueue(quest, quest);
            }
        }

        var result = new List<string>(allQuests.Count);
        while (pq.Count > 0)
        {
            string current = pq.Dequeue();
            result.Add(current);

            foreach (var dep in dependents[current])
            {
                inDegree[dep]--;
                if (inDegree[dep] == 0)
                {
                    pq.Enqueue(dep, dep);
                }
            }
        }

        if (result.Count < allQuests.Count)
        {
            throw new InvalidOperationException("Cycle detected in quest prerequisites.");
        }

        return result;
    }
}