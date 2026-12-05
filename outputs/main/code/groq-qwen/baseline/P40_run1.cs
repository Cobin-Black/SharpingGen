public class CommandHistory
{
    public int Value { get; private set; }

    private readonly System.Collections.Generic.Stack<int> _undoStack = new System.Collections.Generic.Stack<int>();
    private readonly System.Collections.Generic.Stack<int> _redoStack = new System.Collections.Generic.Stack<int>();

    public CommandHistory()
    {
        Value = 0;
    }

    public void Execute(int delta)
    {
        Value += delta;
        _undoStack.Push(delta);
        _redoStack.Clear();
    }

    public bool Undo()
    {
        if (_undoStack.Count == 0)
            return false;

        int delta = _undoStack.Pop();
        Value -= delta;
        _redoStack.Push(delta);
        return true;
    }

    public bool Redo()
    {
        if (_redoStack.Count == 0)
            return false;

        int delta = _redoStack.Pop();
        Value += delta;
        _undoStack.Push(delta);
        return true;
    }
}