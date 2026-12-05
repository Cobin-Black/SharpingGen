using System;
using System.Collections.Generic;

public class EventBus
{
    private readonly Dictionary<string, List<Action<object>>> _handlers = new Dictionary<string, List<Action<object>>>();

    public void Subscribe(string eventName, Action<object> handler)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));
        if (handler == null) throw new ArgumentNullException(nameof(handler));
        if (!_handlers.TryGetValue(eventName, out var list))
        {
            list = new List<Action<object>>();
            _handlers[eventName] = list;
        }
        list.Add(handler);
    }

    public bool Unsubscribe(string eventName, Action<object> handler)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));
        if (handler == null) throw new ArgumentNullException(nameof(handler));
        if (_handlers.TryGetValue(eventName, out var list))
        {
            int idx = list.IndexOf(handler);
            if (idx >= 0)
            {
                list.RemoveAt(idx);
                if (list.Count == 0) _handlers.Remove(eventName);
                return true;
            }
        }
        return false;
    }

    public int Publish(string eventName, object payload)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));
        if (!_handlers.TryGetValue(eventName, out var list) || list.Count == 0) return 0;

        // Snapshot the current list so that Subscribe/Unsubscribe calls made
        // during a Publish only take effect from the NEXT Publish.
        var snapshot = new List<Action<object>>(list);
        foreach (var h in snapshot) h(payload);
        return snapshot.Count;
    }
}