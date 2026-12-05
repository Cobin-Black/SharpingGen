public class CommandHistory
{
    public int Value { get; private set; }

    private readonly List<int> _undoStack = new List<int>();
    private readonly List<int> _redoStack = new List<int>();

    public CommandHistory()
    {
        Value = 0;
    }

    public void Execute(int delta)
    {
        Value += delta;
        _undoStack.Add(delta);
        _redoStack.Clear();
    }

    public bool Undo()
    {
        if (_undoStack.Count == 0)
            return false;

        int delta = _undoStack[_undoStack.Count - 1];
        _undoStack.RemoveAt(_undoStack.Count - 1);
        Value -= delta;
        _redoStack.Add(delta);
        return true;
    }

    public bool Redo()
    {
        if (_redoStack.Count == 0)
            return false;

        int delta = _redoStack[_redoStack.Count - 1];
        _redoStack.RemoveAt(_redoStack.Count - 1);
        Value += delta;
        _undoStack.Add(delta);
        return true;
    }
}