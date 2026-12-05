using System;

public class MinHeap
{
    private int[] _data;
    private int _size;

    public MinHeap()
    {
        _data = new int[16];
        _size = 0;
    }

    public int Count => _size;

    public void Push(int value)
    {
        if (_size == _data.Length)
        {
            Array.Resize(ref _data, _data.Length * 2);
        }
        _data[_size] = value;
        _size++;
        SiftUp(_size - 1);
    }

    public int Pop()
    {
        if (_size == 0)
        {
            throw new InvalidOperationException("Cannot pop from an empty heap.");
        }
        int min = _data[0];
        _data[0] = _data[_size - 1];
        _size--;
        if (_size > 0)
        {
            SiftDown(0);
        }
        return min;
    }

    public int Peek()
    {
        if (_size == 0)
        {
            throw new InvalidOperationException("Cannot peek at an empty heap.");
        }
        return _data[0];
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (_data[index] < _data[parent])
            {
                Swap(index, parent);
                index = parent;
            }
            else
            {
                break;
            }
        }
    }

    private void SiftDown(int index)
    {
        while (true)
        {
            int smallest = index;
            int left = 2 * index + 1;
            int right = 2 * index + 2;

            if (left < _size && _data[left] < _data[smallest])
            {
                smallest = left;
            }
            if (right < _size && _data[right] < _data[smallest])
            {
                smallest = right;
            }

            if (smallest != index)
            {
                Swap(index, smallest);
                index = smallest;
            }
            else
            {
                break;
            }
        }
    }

    private void Swap(int i, int j)
    {
        int temp = _data[i];
        _data[i] = _data[j];
        _data[j] = temp;
    }
}