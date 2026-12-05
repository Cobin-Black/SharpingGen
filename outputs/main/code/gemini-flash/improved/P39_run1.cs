using System;
using System.Collections.Generic;

public class EventBus
{
    private readonly Dictionary<string, List<Action<object>>> _subscribers = new Dictionary<string, List<Action<object>>>();

    public void Subscribe(string eventName, Action<object> handler)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));
        if (handler == null) return;

        if (!_subscribers.TryGetValue(eventName, out var list))
        {
            list = new List<Action<object>>();
            _subscribers[eventName] = list;
        }

        list.Add(handler);
    }

    public bool Unsubscribe(string eventName, Action<object> handler)
    {
        if (eventName == null || handler == null) return false;

        if (_subscribers.TryGetValue(eventName, out var list))
        {
            bool removed = list.Remove(handler);
            if (list.Count == 0)
            {
                _subscribers.Remove(eventName);
            }
            return removed;
        }

        return false;
    }

    public int Publish(string eventName, object payload)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));

        if (!_subscribers.TryGetValue(eventName, out var list) || list.Count == 0)
        {
            return 0;
        }

        // Snapshot subscribers so modifications during Publish take effect on the next Publish
        var snapshot = list.ToArray();
        foreach (var handler in snapshot)
        {
            handler(payload);
        }

        return snapshot.Length;
    }
}