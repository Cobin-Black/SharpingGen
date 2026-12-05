using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<string> QuestOrder(Dictionary<string, List<string>> prerequisites)
    {
        if (prerequisites == null || prerequisites.Count == 0) return new List<string>();

        // Collect all quest names (keys plus any names appearing in prerequisite lists).
        var allQuests = new HashSet<string>();
        foreach (var key in prerequisites.Keys) allQuests.Add(key);
        foreach (var list in prerequisites.Values)
            if (list != null)
                foreach (var q in list) allQuests.Add(q);

        var result = new List<string>();
        var inProgress = new HashSet<string>();
        var completed = new HashSet<string>();

        foreach (var quest in allQuests.OrderBy(q => q, StringComparer.Ordinal))
            Visit(quest, prerequisites, inProgress, completed, result);

        return result;
    }

    private static void Visit(string quest, Dictionary<string, List<string>> prerequisites,
                              HashSet<string> inProgress, HashSet<string> completed, List<string> result)
    {
        if (completed.Contains(quest)) return;
        if (inProgress.Contains(quest)) throw new InvalidOperationException("Cycle detected");

        inProgress.Add(quest);

        var prereqs = prerequisites.TryGetValue(quest, out var list) ? list : null;
        if (prereqs != null)
        {
            foreach (var p in prereqs.OrderBy(x => x, StringComparer.Ordinal))
                Visit(p, prerequisites, inProgress, completed, result);
        }

        inProgress.Remove(quest);
        completed.Add(quest);
        result.Add(quest);
    }
}