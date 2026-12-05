public class Cooldown
{
    private readonly float _duration;
    private float _lastUseTime;
    private bool _hasBeenUsed;

    public Cooldown(float duration)
    {
        if (duration < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration cannot be negative.");
        }
        _duration = duration;
        _lastUseTime = float.MinValue;
        _hasBeenUsed = false;
    }

    public bool IsReady(float currentTime)
    {
        if (!_hasBeenUsed)
        {
            return true;
        }
        return currentTime >= _lastUseTime + _duration;
    }

    public bool TryUse(float currentTime)
    {
        if (IsReady(currentTime))
        {
            _lastUseTime = currentTime;
            _hasBeenUsed = true;
            return true;
        }
        return false;
    }

    public float Remaining(float currentTime)
    {
        if (!_hasBeenUsed)
        {
            return 0f;
        }
        float readyTime = _lastUseTime + _duration;
        float remaining = readyTime - currentTime;
        return remaining > 0 ? remaining : 0f;
    }
}