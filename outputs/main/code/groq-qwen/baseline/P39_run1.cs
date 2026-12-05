using System;
using System.Collections.Generic;

public class EventBus
{
    private readonly Dictionary<string, List<Action<object>>> _subscriptions = new Dictionary<string, List<Action<object>>>();
    
    // Snapshot of subscriptions for the current publish cycle
    private readonly Dictionary<string, List<Action<object>>> _snapshot = new Dictionary<string, List<Action<object>>>();
    private bool _isPublishing = false;

    public void Subscribe(string eventName, Action<object> handler)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        if (_isPublishing)
        {
            // During publish, add to the active list but it won't be called in this publish
            // We need to track changes for the next publish. The simplest approach:
            // We maintain a separate "pending" structure or we just add to the main list
            // and ensure we snapshot at the start of Publish.
            // Since we snapshot at the start of Publish, any changes during Publish
            // will modify _subscriptions but not the current snapshot.
        }

        if (!_subscriptions.ContainsKey(eventName))
        {
            _subscriptions[eventName] = new List<Action<object>>();
        }
        _subscriptions[eventName].Add(handler);
    }

    public bool Unsubscribe(string eventName, Action<object> handler)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        if (_subscriptions.TryGetValue(eventName, out var handlers))
        {
            int index = handlers.IndexOf(handler);
            if (index >= 0)
            {
                handlers.RemoveAt(index);
                return true;
            }
        }
        return false;
    }

    public int Publish(string eventName, object payload)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));

        // Take a snapshot of the current handlers for this event
        List<Action<object>> currentHandlers;
        if (_subscriptions.TryGetValue(eventName, out var handlers))
        {
            currentHandlers = new List<Action<object>>(handlers);
        }
        else
        {
            currentHandlers = new List<Action<object>>();
        }

        _isPublishing = true;
        try
        {
            foreach (var handler in currentHandlers)
            {
                handler(payload);
            }
        }
        finally
        {
            _isPublishing = false;
        }

        return currentHandlers.Count;
    }
}