using System;

public class Cooldown
{
    private readonly float _duration;
    private float _lastUseTime;
    private bool _used;

    public Cooldown(float duration)
    {
        if (duration < 0)
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be non-negative.");
        _duration = duration;
        _lastUseTime = 0;
        _used = false;
    }

    public bool IsReady(float currentTime)
    {
        if (!_used)
            return true;
        return currentTime >= _lastUseTime + _duration;
    }

    public bool TryUse(float currentTime)
    {
        if (IsReady(currentTime))
        {
            _lastUseTime = currentTime;
            _used = true;
            return true;
        }
        return false;
    }

    public float Remaining(float currentTime)
    {
        if (!_used)
            return 0;
        float readyTime = _lastUseTime + _duration;
        if (currentTime >= readyTime)
            return 0;
        return readyTime - currentTime;
    }
}