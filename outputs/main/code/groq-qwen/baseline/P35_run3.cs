using System;
using System.Collections;

public class RingBuffer<T>
{
    private readonly T[] _buffer;
    private int _head; // next position to write
    private int _count;
    private int _oldest; // index of the oldest item in the buffer

    public RingBuffer(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
        }
        _buffer = new T[capacity];
        _head = 0;
        _count = 0;
        _oldest = 0;
    }

    public int Capacity => _buffer.Length;

    public int Count => _count;

    public void Add(T item)
    {
        _buffer[_head] = item;
        _head = (_head + 1) % Capacity;
        if (_count < Capacity)
        {
            _count++;
        }
        else
        {
            // buffer is full, overwrite oldest; advance oldest
            _oldest = (_oldest + 1) % Capacity;
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 0 and Count - 1.");
            }
            int pos = (_oldest + index) % Capacity;
            return _buffer[pos];
        }
    }

    public T[] ToArray()
    {
        var result = new T[_count];
        for (int i = 0; i < _count; i++)
        {
            result[i] = this[i];
        }
        return result;
    }
}