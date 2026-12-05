using System;
using System.Collections.Generic;

public class MinHeap
{
    private readonly List<int> _elements = new List<int>();

    /// <summary>
    /// Gets the number of elements stored in the heap.
    /// </summary>
    public int Count => _elements.Count;

    /// <summary>
    /// Adds a value to the heap.
    /// </summary>
    public void Push(int value)
    {
        _elements.Add(value);
        SiftUp(_elements.Count - 1);
    }

    /// <summary>
    /// Removes and returns the smallest value in the heap.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the heap is empty.</exception>
    public int Pop()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Cannot pop from an empty heap.");
        }

        int result = _elements[0];
        int lastIndex = _elements.Count - 1;
        
        // Move the last element to the root and remove the duplicate at the end
        _elements[0] = _elements[lastIndex];
        _elements.RemoveAt(lastIndex);

        // Restore heap property if elements remain
        if (_elements.Count > 0)
        {
            SiftDown(0);
        }

        return result;
    }

    /// <summary>
    /// Returns the smallest value in the heap without removing it.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the heap is empty.</exception>
    public int Peek()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Cannot peek an empty heap.");
        }

        return _elements[0];
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            
            if (_elements[index] >= _elements[parentIndex])
            {
                break;
            }

            Swap(index, parentIndex);
            index = parentIndex;
        }
    }

    private void SiftDown(int index)
    {
        while (true)
        {
            int minIndex = index;
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;

            if (leftChild < _elements.Count && _elements[leftChild] < _elements[minIndex])
            {
                minIndex = leftChild;
            }

            if (rightChild < _elements.Count && _elements[rightChild] < _elements[minIndex])
            {
                minIndex = rightChild;
            }

            if (minIndex == index)
            {
                break;
            }

            Swap(index, minIndex);
            index = minIndex;
        }
    }

    private void Swap(int i, int j)
    {
        int temp = _elements[i];
        _elements[i] = _elements[j];
        _elements[j] = temp;
    }
}