using System.Collections.Generic;

public class CommandHistory
{
    private readonly List<int> _undoStack = new List<int>();
    private readonly List<int> _redoStack = new List<int>();
    private int _value;

    public int Value => _value;

    public void Execute(int delta)
    {
        _value += delta;
        _undoStack.Add(delta);
        _redoStack.Clear();
    }

    public bool Undo()
    {
        if (_undoStack.Count == 0)
            return false;

        int delta = _undoStack[_undoStack.Count - 1];
        _undoStack.RemoveAt(_undoStack.Count - 1);
        _value -= delta;
        _redoStack.Add(delta);
        return true;
    }

    public bool Redo()
    {
        if (_redoStack.Count == 0)
            return false;

        int delta = _redoStack[_redoStack.Count - 1];
        _redoStack.RemoveAt(_redoStack.Count - 1);
        _value += delta;
        _undoStack.Add(delta);
        return true;
    }
}