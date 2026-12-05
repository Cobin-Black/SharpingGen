using System;

public class RingBuffer<T>
{
    private readonly T[] _items;
    private int _start;

    public RingBuffer(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
        }

        Capacity = capacity;
        _items = new T[capacity];
        _start = 0;
        Count = 0;
    }

    public int Capacity { get; }

    public int Count { get; private set; }

    public void Add(T item)
    {
        if (Count < Capacity)
        {
            int index = (_start + Count) % Capacity;
            _items[index] = item;
            Count++;
        }
        else
        {
            // Buffer is full: overwrite oldest item at _start and advance _start
            _items[_start] = item;
            _start = (_start + 1) % Capacity;
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be non-negative and less than Count.");
            }

            int actualIndex = (_start + index) % Capacity;
            return _items[actualIndex];
        }
    }

    public T[] ToArray()
    {
        T[] result = new T[Count];

        if (Count > 0)
        {
            if (_start + Count <= Capacity)
            {
                Array.Copy(_items, _start, result, 0, Count);
            }
            else
            {
                int firstChunkLength = Capacity - _start;
                Array.Copy(_items, _start, result, 0, firstChunkLength);
                Array.Copy(_items, 0, result, firstChunkLength, Count - firstChunkLength);
            }
        }

        return result;
    }
}