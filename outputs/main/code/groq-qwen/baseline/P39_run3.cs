using System;
using System.Collections.Generic;

public class EventBus
{
    private readonly Dictionary<string, List<Action<object>>> _subscriptions = new Dictionary<string, List<Action<object>>>();

    public void Subscribe(string eventName, Action<object> handler)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        if (!_subscriptions.TryGetValue(eventName, out var handlers))
        {
            handlers = new List<Action<object>>();
            _subscriptions[eventName] = handlers;
        }
        handlers.Add(handler);
    }

    public bool Unsubscribe(string eventName, Action<object> handler)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        if (!_subscriptions.TryGetValue(eventName, out var handlers))
            return false;

        int index = handlers.IndexOf(handler);
        if (index < 0)
            return false;

        handlers.RemoveAt(index);
        return true;
    }

    public int Publish(string eventName, object payload)
    {
        if (eventName == null)
            throw new ArgumentNullException(nameof(eventName));

        if (!_subscriptions.TryGetValue(eventName, out var handlers))
            return 0;

        // Take a snapshot of the current handlers to avoid issues with modifications during publish
        // We need to call each handler in subscription order, but modifications during publish
        // should only take effect from the NEXT publish.
        int count = 0;
        // Use a snapshot list so that additions/removals during publish don't affect this iteration
        var snapshot = handlers.ToList();
        
        // But wait: the requirement says "Handlers may Subscribe/Unsubscribe while a Publish is running; 
        // such changes only take effect from the NEXT Publish (no exceptions, no skipped handlers)."
        // This means we should call all handlers that were subscribed at the start of this Publish.
        // If a handler subscribes during publish, it shouldn't be called in this publish.
        // If a handler unsubscribes during publish, the remaining calls in this publish should still happen
        // because we're using a snapshot.
        
        // However, we need to be careful: if the same handler is subscribed twice at the start, it should be called twice.
        // Using ToList() creates a snapshot of the references at the start of publish.
        
        foreach (var handler in snapshot)
        {
            handler(payload);
            count++;
        }

        return count;
    }
}