using System;

public class RingBuffer<T>
{
    private readonly T[] _buffer;
    private int _head; // index where the next item will be added (0..capacity-1)
    private int _count;

    public int Capacity { get; }
    public int Count => _count;

    public RingBuffer(int capacity)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
        _buffer = new T[capacity];
        Capacity = capacity;
        _head = 0;
        _count = 0;
    }

    public void Add(T item)
    {
        _buffer[_head] = item;
        _head = (_head + 1) % Capacity;
        if (_count < Capacity)
            _count++;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index), $"Index {index} is out of range for a ring buffer with count {_count}.");

            // The oldest item is at position (head - count) mod capacity
            // Index 0 = oldest, index count-1 = newest
            // Position in buffer for index i: (head - count + i) mod capacity
            int pos = _head - _count + index;
            // Handle negative modulo
            if (pos < 0)
                pos += Capacity;
            return _buffer[pos];
        }
    }

    public T[] ToArray()
    {
        T[] result = new T[_count];
        for (int i = 0; i < _count; i++)
        {
            result[i] = this[i];
        }
        return result;
    }
}