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

        // 1. Collect all unique quest names (both keys and items inside prerequisite lists)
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

        // 2. Build the adjacency list and in-degree map
        // adj[A] contains all quests that require quest A to be completed first
        // inDegree[B] contains the number of incomplete prerequisites for quest B
        var inDegree = new Dictionary<string, int>(StringComparer.Ordinal);
        var adj = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        foreach (var quest in allQuests)
        {
            inDegree[quest] = 0;
            adj[quest] = new List<string>();
        }

        foreach (var kvp in prerequisites)
        {
            string quest = kvp.Key;
            if (quest == null) continue;

            if (kvp.Value != null)
            {
                var distinctPrereqs = new HashSet<string>(kvp.Value, StringComparer.Ordinal);
                int prereqCount = 0;

                foreach (var prereq in distinctPrereqs)
                {
                    if (prereq != null)
                    {
                        adj[prereq].Add(quest);
                        prereqCount++;
                    }
                }

                inDegree[quest] = prereqCount;
            }
        }

        // 3. Initialize a min-sorted set with all quests that have 0 prerequisites
        var available = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var quest in allQuests)
        {
            if (inDegree[quest] == 0)
            {
                available.Add(quest);
            }
        }

        // 4. Process quests in lexicographical order
        var result = new List<string>(allQuests.Count);
        while (available.Count > 0)
        {
            // Pick the quest that comes first alphabetically
            string current = available.Min;
            available.Remove(current);
            result.Add(current);

            // Reduce the in-degree of all dependent quests
            foreach (var dependent in adj[current])
            {
                inDegree[dependent]--;
                if (inDegree[dependent] == 0)
                {
                    available.Add(dependent);
                }
            }
        }

        // 5. If not all quests were processed, a cycle exists
        if (result.Count < allQuests.Count)
        {
            throw new InvalidOperationException("A cycle exists among quest prerequisites.");
        }

        return result;
    }
}