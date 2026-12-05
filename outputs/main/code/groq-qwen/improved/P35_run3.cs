using System;

public class RingBuffer<T>
{
    private readonly T[] _buffer;
    private int _head;    // index where the next Add will go
    private int _count;

    public RingBuffer(int capacity)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        _buffer = new T[capacity];
        _head = 0;
        _count = 0;
    }

    public int Capacity => _buffer.Length;
    public int Count => _count;

    public void Add(T item)
    {
        _buffer[_head] = item;
        _head = (_head + 1) % Capacity;
        if (_count < Capacity) _count++;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException(nameof(index));
            int oldest = (_head - _count + Capacity) % Capacity;
            return _buffer[(oldest + index) % Capacity];
        }
    }

    public T[] ToArray()
    {
        var result = new T[_count];
        int oldest = (_head - _count + Capacity) % Capacity;
        for (int i = 0; i < _count; i++)
            result[i] = _buffer[(oldest + i) % Capacity];
        return result;
    }
}