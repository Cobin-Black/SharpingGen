using System;
using System.Collections.Generic;

public class EventBus
{
    private readonly Dictionary<string, List<Action<object>>> _handlers = new Dictionary<string, List<Action<object>>>();
    private readonly HashSet<Action<object>> _subscribing = new HashSet<Action<object>>();
    private readonly HashSet<Action<object>> _unsubscribing = new HashSet<Action<object>>();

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

        if (_subscribing.Contains(handler))
        {
            _unsubscribing.Add(handler);
            return true;
        }

        if (!_handlers.TryGetValue(eventName, out var list)) return false;
        int idx = list.IndexOf(handler);
        if (idx < 0) return false;
        list.RemoveAt(idx);
        if (list.Count == 0) _handlers.Remove(eventName);
        return true;
    }

    public int Publish(string eventName, object payload)
    {
        if (eventName == null) throw new ArgumentNullException(nameof(eventName));

        if (!_handlers.TryGetValue(eventName, out var list)) return 0;

        // Snapshot to ensure mid-publish changes don't affect this iteration.
        var snapshot = new List<Action<object>>(list);
        int called = 0;
        foreach (var h in snapshot)
        {
            h(payload);
            called++;
        }

        // Apply deferred changes now that this publish has completed.
        foreach (var h in _subscribing)
        {
            if (!_handlers.TryGetValue(eventName, out var l))
            {
                l = new List<Action<object>>();
                _handlers[eventName] = l;
            }
            l.Add(h);
        }
        _subscribing.Clear();

        foreach (var h in _unsubscribing)
        {
            if (_handlers.TryGetValue(eventName, out var l))
            {
                l.Remove(h);
                if (l.Count == 0) _handlers.Remove(eventName);
            }
        }
        _unsubscribing.Clear();

        return called;
    }
}