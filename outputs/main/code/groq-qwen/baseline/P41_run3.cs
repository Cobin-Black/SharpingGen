using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<string> QuestOrder(Dictionary<string, List<string>> prerequisites)
    {
        if (prerequisites == null || prerequisites.Count == 0)
            return new List<string>();

        // Build the set of all quests
        var allQuests = new HashSet<string>();
        foreach (var key in prerequisites.Keys)
        {
            allQuests.Add(key);
            if (prerequisites[key] != null)
            {
                foreach (var prereq in prerequisites[key])
                {
                    allQuests.Add(prereq);
                }
            }
        }

        // Build the graph: for each quest, determine its prerequisites
        // We need: quest -> list of prerequisites, and prereq -> list of quests that depend on it
        var inDegree = new Dictionary<string, int>();
        var dependents = new Dictionary<string, List<string>>(); // prereq -> quests that require it

        foreach (var quest in allQuests)
        {
            inDegree[quest] = 0;
            dependents[quest] = new List<string>();
        }

        foreach (var kvp in prerequisites)
        {
            var quest = kvp.Key;
            var prereqs = kvp.Value;
            if (prereqs == null) continue;
            foreach (var prereq in prereqs)
            {
                inDegree[quest]++;
                dependents[prereq].Add(quest);
            }
        }

        // Use a min-heap (priority queue) to always pick the alphabetically smallest available quest
        // We'll use a SortedSet or a priority queue. Since C# doesn't have a built-in min-heap with strings,
        // we can use a SortedSet<string> for efficiency, or just a list and sort.
        // For clarity and correctness with potential large inputs, let's use a SortedSet.
        
        var available = new SortedSet<string>();
        foreach (var quest in allQuests)
        {
            if (inDegree[quest] == 0)
            {
                available.Add(quest);
            }
        }

        var result = new List<string>();
        var visitedCount = 0;

        while (available.Count > 0)
        {
            // Get the alphabetically smallest quest
            var quest = available.Min;
            available.Remove(quest);
            result.Add(quest);
            visitedCount++;

            // For each dependent quest, decrement its in-degree
            foreach (var dependent in dependents[quest])
            {
                inDegree[dependent]--;
                if (inDegree[dependent] == 0)
                {
                    available.Add(dependent);
                }
            }
        }

        if (visitedCount != allQuests.Count)
        {
            throw new InvalidOperationException("Cycle detected in prerequisites");
        }

        return result;
    }
}