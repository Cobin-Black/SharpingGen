using System.Collections.Generic;

public class CommandHistory
{
    private readonly Stack<int> _undo = new Stack<int>();
    private readonly Stack<int> _redo = new Stack<int>();
    private int _value = 0;

    public int Value => _value;

    public void Execute(int delta)
    {
        _value += delta;
        _undo.Push(delta);
        _redo.Clear();
    }

    public bool Undo()
    {
        if (_undo.Count == 0) return false;
        int delta = _undo.Pop();
        _value -= delta;
        _redo.Push(delta);
        return true;
    }

    public bool Redo()
    {
        if (_redo.Count == 0) return false;
        int delta = _redo.Pop();
        _value += delta;
        _undo.Push(delta);
        return true;
    }
}