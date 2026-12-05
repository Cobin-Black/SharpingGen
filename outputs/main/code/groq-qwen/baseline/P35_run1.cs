using System;

public class RingBuffer<T>
{
    private readonly T[] _buffer;
    private int _head; // index of the next position to write
    private int _count; // number of items currently in the buffer

    public RingBuffer(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }
        _buffer = new T[capacity];
        _head = 0;
        _count = 0;
    }

    public int Capacity => _buffer.Length;

    public int Count => _count;

    public void Add(T item)
    {
        _buffer[_head] = item;
        _head = (_head + 1) % _buffer.Length;
        if (_count < _buffer.Length)
        {
            _count++;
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
            // The oldest item is at (_head - _count + _buffer.Length) % _buffer.Length
            int oldestIndex = (_head - _count + _buffer.Length) % _buffer.Length;
            int actualIndex = (oldestIndex + index) % _buffer.Length;
            return _buffer[actualIndex];
        }
    }

    public T[] ToArray()
    {
        var result = new T[_count];
        int oldestIndex = (_head - _count + _buffer.Length) % _buffer.Length;
        for (int i = 0; i < _count; i++)
        {
            int actualIndex = (oldestIndex + i) % _buffer.Length;
            result[i] = _buffer[actualIndex];
        }
        return result;
    }
}