using System;

public class Cooldown
{
    private readonly float _duration;
    private float _lastUseTime;
    private bool _hasBeenUsed;

    public Cooldown(float duration)
    {
        if (duration < 0) throw new ArgumentOutOfRangeException(nameof(duration));
        _duration = duration;
        _lastUseTime = 0f;
        _hasBeenUsed = false;
    }

    public bool IsReady(float currentTime)
    {
        if (!_hasBeenUsed) return true;
        return currentTime >= _lastUseTime + _duration;
    }

    public bool TryUse(float currentTime)
    {
        if (!IsReady(currentTime)) return false;
        _lastUseTime = currentTime;
        _hasBeenUsed = true;
        return true;
    }

    public float Remaining(float currentTime)
    {
        if (!_hasBeenUsed) return 0f;
        float readyTime = _lastUseTime + _duration;
        float remaining = readyTime - currentTime;
        return remaining > 0f ? remaining : 0f;
    }
}