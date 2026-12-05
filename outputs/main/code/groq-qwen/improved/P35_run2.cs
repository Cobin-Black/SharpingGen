using System;

public class RingBuffer<T>
{
    private readonly T[] _items;
    private int _start;   // index of the oldest item in _items
    private int _count;

    public int Capacity { get; }

    public int Count => _count;

    public RingBuffer(int capacity)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        Capacity = capacity;
        _items = new T[capacity];
        _start = 0;
        _count = 0;
    }

    public void Add(T item)
    {
        int writeIndex;
        if (_count < Capacity)
        {
            writeIndex = (_start + _count) % Capacity;
            _count++;
        }
        else
        {
            // full: overwrite oldest, advance start
            writeIndex = _start;
            _start = (_start + 1) % Capacity;
        }
        _items[writeIndex] = item;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));
            return _items[(_start + index) % Capacity];
        }
    }

    public T[] ToArray()
    {
        var result = new T[_count];
        for (int i = 0; i < _count; i++)
            result[i] = _items[(_start + i) % Capacity];
        return result;
    }
}