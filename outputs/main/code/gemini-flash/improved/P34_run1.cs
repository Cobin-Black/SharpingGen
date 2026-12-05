using System;
using System.Collections.Generic;

public class MinHeap
{
    private readonly List<int> _elements = new List<int>();

    public int Count => _elements.Count;

    public void Push(int value)
    {
        _elements.Add(value);
        SiftUp(_elements.Count - 1);
    }

    public int Peek()
    {
        if (_elements.Count == 0)
        {
            throw new InvalidOperationException("Heap is empty.");
        }
        return _elements[0];
    }

    public int Pop()
    {
        if (_elements.Count == 0)
        {
            throw new InvalidOperationException("Heap is empty.");
        }

        int result = _elements[0];
        int lastIndex = _elements.Count - 1;
        _elements[0] = _elements[lastIndex];
        _elements.RemoveAt(lastIndex);

        if (_elements.Count > 0)
        {
            SiftDown(0);
        }

        return result;
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (_elements[index] < _elements[parentIndex])
            {
                Swap(index, parentIndex);
                index = parentIndex;
            }
            else
            {
                break;
            }
        }
    }

    private void SiftDown(int index)
    {
        int count = _elements.Count;
        while (true)
        {
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;
            int smallest = index;

            if (leftChild < count && _elements[leftChild] < _elements[smallest])
            {
                smallest = leftChild;
            }

            if (rightChild < count && _elements[rightChild] < _elements[smallest])
            {
                smallest = rightChild;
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
        int temp = _elements[i];
        _elements[i] = _elements[j];
        _elements[j] = temp;
    }
}