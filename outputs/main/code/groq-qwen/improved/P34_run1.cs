using System;
using System.Collections.Generic;

public class MinHeap
{
    private readonly List<int> _heap = new List<int>();

    public int Count => _heap.Count;

    public void Push(int value)
    {
        _heap.Add(value);
        int i = _heap.Count - 1;
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (_heap[parent] <= _heap[i]) break;
            (_heap[parent], _heap[i]) = (_heap[i], _heap[parent]);
            i = parent;
        }
    }

    public int Pop()
    {
        if (_heap.Count == 0) throw new InvalidOperationException();
        int top = _heap[0];
        int last = _heap.Count - 1;
        _heap[0] = _heap[last];
        _heap.RemoveAt(last);
        if (_heap.Count > 0)
        {
            int i = 0;
            int n = _heap.Count;
            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int smallest = i;
                if (left < n && _heap[left] < _heap[smallest]) smallest = left;
                if (right < n && _heap[right] < _heap[smallest]) smallest = right;
                if (smallest == i) break;
                (_heap[i], _heap[smallest]) = (_heap[smallest], _heap[i]);
                i = smallest;
            }
        }
        return top;
    }

    public int Peek()
    {
        if (_heap.Count == 0) throw new InvalidOperationException();
        return _heap[0];
    }
}