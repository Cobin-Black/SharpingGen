using System;
using System.Collections.Generic;

public class MinHeap
{
    private readonly List<int> _items = new List<int>();

    public int Count => _items.Count;

    public void Push(int value)
    {
        _items.Add(value);
        int i = _items.Count - 1;
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (_items[parent] <= _items[i]) break;
            (_items[parent], _items[i]) = (_items[i], _items[parent]);
            i = parent;
        }
    }

    public int Pop()
    {
        if (_items.Count == 0) throw new InvalidOperationException("Heap is empty");
        int top = _items[0];
        int last = _items.Count - 1;
        _items[0] = _items[last];
        _items.RemoveAt(last);
        if (_items.Count > 0)
        {
            int i = 0;
            int n = _items.Count;
            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int smallest = i;
                if (left < n && _items[left] < _items[smallest]) smallest = left;
                if (right < n && _items[right] < _items[smallest]) smallest = right;
                if (smallest == i) break;
                (_items[i], _items[smallest]) = (_items[smallest], _items[i]);
                i = smallest;
            }
        }
        return top;
    }

    public int Peek()
    {
        if (_items.Count == 0) throw new InvalidOperationException("Heap is empty");
        return _items[0];
    }
}