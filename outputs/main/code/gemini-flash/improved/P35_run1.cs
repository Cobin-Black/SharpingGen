using System;

public class RingBuffer<T>
{
    private readonly T[] _buffer;
    private int _start;
    private int _count;

    public RingBuffer(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
        }

        _buffer = new T[capacity];
        _start = 0;
        _count = 0;
    }

    public int Capacity => _buffer.Length;

    public int Count => _count;

    public void Add(T item)
    {
        if (_count < Capacity)
        {
            int index = (_start + _count) % Capacity;
            _buffer[index] = item;
            _count++;
        }
        else
        {
            _buffer[_start] = item;
            _start = (_start + 1) % Capacity;
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            int actualIndex = (_start + index) % Capacity;
            return _buffer[actualIndex];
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