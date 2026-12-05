using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<string> QuestOrder(Dictionary<string, List<string>> prerequisites)
    {
        if (prerequisites == null || prerequisites.Count == 0)
            return new List<string>();

        // Collect all quests: keys and all values in prerequisite lists
        HashSet<string> allQuests = new HashSet<string>();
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

        // Build adjacency: prereq -> list of quests that depend on it
        // And in-degree: number of prerequisites for each quest
        Dictionary<string, List<string>> dependents = new Dictionary<string, List<string>>();
        Dictionary<string, int> inDegree = new Dictionary<string, int>();

        // Initialize
        foreach (var quest in allQuests)
        {
            inDegree[quest] = 0;
            if (!dependents.ContainsKey(quest))
                dependents[quest] = new List<string>();
        }

        // Build graph
        foreach (var kvp in prerequisites)
        {
            string quest = kvp.Key;
            List<string> prereqs = kvp.Value;
            if (prereqs == null)
                continue;
            foreach (var prereq in prereqs)
            {
                // prereq must be completed before quest
                inDegree[quest]++;
                if (!dependents.ContainsKey(prereq))
                    dependents[prereq] = new List<string>();
                dependents[prereq].Add(quest);
            }
        }

        // Use a min-heap (priority queue) for alphabetical (ordinal) order
        // C# doesn't have a built-in priority queue, so we can use a SortedSet or 
        // simulate with a list. For simplicity and correctness, we'll use a SortedSet<string>
        // with ordinal comparison.
        
        // Start with all quests that have in-degree 0
        var available = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var quest in allQuests)
        {
            if (inDegree[quest] == 0)
            {
                available.Add(quest);
            }
        }

        List<string> result = new List<string>();

        while (available.Count > 0)
        {
            // Pick the first (alphabetically smallest) quest
            string current = available.First();
            available.Remove(current);
            result.Add(current);

            // For each dependent quest, decrease in-degree
            if (dependents.ContainsKey(current))
            {
                foreach (var dependent in dependents[current])
                {
                    inDegree[dependent]--;
                    if (inDegree[dependent] == 0)
                    {
                        available.Add(dependent);
                    }
                }
            }
        }

        // Check for cycles
        if (result.Count != allQuests.Count)
        {
            throw new InvalidOperationException("Cycle detected in prerequisites");
        }

        return result;
    }
}