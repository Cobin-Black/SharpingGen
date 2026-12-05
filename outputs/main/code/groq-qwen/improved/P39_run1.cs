using System;
using System.Collections.Generic;

public class EventBus
{
    private readonly Dictionary<string, List<Action<object>>> _subscribers = new Dictionary<string, List<Action<object>>>();

    public void Subscribe(string eventName, Action<object> handler)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));
        if (handler == null) throw new ArgumentNullException(nameof(handler));

        if (!_subscribers.TryGetValue(eventName, out var list))
        {
            list = new List<Action<object>>();
            _subscribers[eventName] = list;
        }
        list.Add(handler);
    }

    public bool Unsubscribe(string eventName, Action<object> handler)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));
        if (handler == null) throw new ArgumentNullException(nameof(handler));

        if (!_subscribers.TryGetValue(eventName, out var list)) return false;
        return list.Remove(handler);
    }

    public int Publish(string eventName, object payload)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));

        if (!_subscribers.TryGetValue(eventName, out var list) || list.Count == 0)
            return 0;

        // Snapshot so Subscribe/Unsubscribe during Publish only affect the next Publish.
        var snapshot = list.ToArray();
        foreach (var h in snapshot) h(payload);
        return snapshot.Length;
    }
}