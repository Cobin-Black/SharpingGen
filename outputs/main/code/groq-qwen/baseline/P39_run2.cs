using System;
using System.Collections.Generic;

public class EventBus
{
    // Store handlers per event name. We use a List to maintain order.
    private readonly Dictionary<string, List<Action<object>>> _subscribers = new Dictionary<string, List<Action<object>>>();

    public void Subscribe(string eventName, Action<object> handler)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        if (!_subscribers.TryGetValue(eventName, out var list))
        {
            list = new List<Action<object>>();
            _subscribers[eventName] = list;
        }
        list.Add(handler);
    }

    public bool Unsubscribe(string eventName, Action<object> handler)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        if (!_subscribers.TryGetValue(eventName, out var list))
            return false;

        int index = list.IndexOf(handler);
        if (index < 0)
            return false;

        list.RemoveAt(index);
        if (list.Count == 0)
        {
            // Optional: clean up empty list
            _subscribers.Remove(eventName);
        }
        return true;
    }

    public int Publish(string eventName, object payload)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));

        // Take a snapshot of the current handlers for this event.
        // This ensures that any Subscribe/Unsubscribe calls during the publish
        // do not affect the current publish cycle.
        List<Action<object>> snapshot = null;

        if (_subscribers.TryGetValue(eventName, out var list))
        {
            snapshot = new List<Action<object>>(list);
        }

        if (snapshot == null || snapshot.Count == 0)
            return 0;

        int count = 0;
        for (int i = 0; i < snapshot.Count; i++)
        {
            snapshot[i](payload);
            count++;
        }

        return count;
    }
}