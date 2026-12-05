public class Cooldown
{
    private readonly float _duration;
    private float _lastUseTime;
    private bool _hasBeenUsed;

    public Cooldown(float duration)
    {
        if (duration < 0)
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration cannot be negative.");
        _duration = duration;
        _lastUseTime = 0;
        _hasBeenUsed = false;
    }

    public bool IsReady(float currentTime)
    {
        if (!_hasBeenUsed)
            return true;
        return currentTime >= _lastUseTime + _duration;
    }

    public bool TryUse(float currentTime)
    {
        if (!IsReady(currentTime))
            return false;
        _lastUseTime = currentTime;
        _hasBeenUsed = true;
        return true;
    }

    public float Remaining(float currentTime)
    {
        if (!_hasBeenUsed)
            return 0;
        float readyTime = _lastUseTime + _duration;
        if (currentTime >= readyTime)
            return 0;
        return readyTime - currentTime;
    }
}