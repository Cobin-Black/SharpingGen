using System;
using System.Collections.Generic;

public class EventBus
{
    private readonly Dictionary<string, List<Action<object>>> _events = new Dictionary<string, List<Action<object>>>();

    public void Subscribe(string eventName, Action<object> handler)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        if (!_events.TryGetValue(eventName, out var list))
        {
            list = new List<Action<object>>();
            _events[eventName] = list;
        }

        list.Add(handler);
    }

    public bool Unsubscribe(string eventName, Action<object> handler)
    {
        if (eventName == null || handler == null)
            return false;

        if (_events.TryGetValue(eventName, out var list))
        {
            bool removed = list.Remove(handler);
            if (list.Count == 0)
            {
                _events.Remove(eventName);
            }
            return removed;
        }

        return false;
    }

    public int Publish(string eventName, object payload)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));

        if (!_events.TryGetValue(eventName, out var list) || list.Count == 0)
        {
            return 0;
        }

        // Snapshot the current handlers array to safely handle any Subscribe/Unsubscribe
        // calls executed by handlers during this Publish cycle.
        var snapshot = list.ToArray();
        foreach (var handler in snapshot)
        {
            handler(payload);
        }

        return snapshot.Length;
    }
}