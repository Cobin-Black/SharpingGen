using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<string> QuestOrder(Dictionary<string, List<string>> prerequisites)
    {
        if (prerequisites == null || prerequisites.Count == 0)
            return new List<string>();

        // Collect all quest names
        var allQuests = new HashSet<string>();
        foreach (var kvp in prerequisites)
        {
            allQuests.Add(kvp.Key);
            if (kvp.Value != null)
            {
                foreach (var prereq in kvp.Value)
                {
                    allQuests.Add(prereq);
                }
            }
        }

        // Build in-degree map and adjacency list
        // inDegree[quest] = number of prerequisites not yet satisfied
        // adjacency[prereq] -> list of quests that depend on prereq
        var inDegree = new Dictionary<string, int>();
        var adjacency = new Dictionary<string, List<string>>();

        foreach (var quest in allQuests)
        {
            inDegree[quest] = 0;
            adjacency[quest] = new List<string>();
        }

        foreach (var kvp in prerequisites)
        {
            var quest = kvp.Key;
            if (kvp.Value == null) continue;
            foreach (var prereq in kvp.Value)
            {
                // prereq must be completed before quest
                adjacency[prereq].Add(quest);
                inDegree[quest]++;
            }
        }

        // Use a min-heap (priority queue) to always pick the alphabetically smallest available quest
        // C# doesn't have a built-in min-heap with custom comparator easily, so we use SortedSet or a simple approach
        // Since we need ordinal alphabetical order, we can use a SortedSet<string> with StringComparer.Ordinal
        var available = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var kvp in inDegree)
        {
            if (kvp.Value == 0)
            {
                available.Add(kvp.Key);
            }
        }

        var result = new List<string>();
        int processed = 0;

        while (available.Count > 0)
        {
            var quest = available.Min;
            available.Remove(quest);
            result.Add(quest);
            processed++;

            foreach (var next in adjacency[quest])
            {
                inDegree[next]--;
                if (inDegree[next] == 0)
                {
                    available.Add(next);
                }
            }
        }

        if (processed != allQuests.Count)
        {
            throw new InvalidOperationException("Cycle detected in quest prerequisites");
        }

        return result;
    }
}