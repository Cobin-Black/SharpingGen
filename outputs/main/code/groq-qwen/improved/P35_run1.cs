using System;

public class RingBuffer<T>
{
    private readonly T[] _items;
    private int _head;   // index where the next item will be written; also points to oldest when full
    private int _count;

    public RingBuffer(int capacity)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        _items = new T[capacity];
        Capacity = capacity;
        _head = 0;
        _count = 0;
    }

    public int Capacity { get; }
    public int Count => _count;

    public void Add(T item)
    {
        _items[_head] = item;
        _head = (_head + 1) % Capacity;
        if (_count < Capacity) _count++;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException(nameof(index));
            int oldest = _count < Capacity ? 0 : _head;
            return _items[(oldest + index) % Capacity];
        }
    }

    public T[] ToArray()
    {
        var result = new T[_count];
        for (int i = 0; i < _count; i++) result[i] = this[i];
        return result;
    }
}