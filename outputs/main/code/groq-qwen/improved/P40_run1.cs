using System;
using System.Collections.Generic;

public class CommandHistory
{
    private readonly Stack<int> _undoStack = new Stack<int>();
    private readonly Stack<int> _redoStack = new Stack<int>();
    private int _value = 0;

    public int Value => _value;

    public void Execute(int delta)
    {
        _value += delta;
        _undoStack.Push(delta);
        _redoStack.Clear();
    }

    public bool Undo()
    {
        if (_undoStack.Count == 0) return false;
        int delta = _undoStack.Pop();
        _value -= delta;
        _redoStack.Push(delta);
        return true;
    }

    public bool Redo()
    {
        if (_redoStack.Count == 0) return false;
        int delta = _redoStack.Pop();
        _value += delta;
        _undoStack.Push(delta);
        return true;
    }
}