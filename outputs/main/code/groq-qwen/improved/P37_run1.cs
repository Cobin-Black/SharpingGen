using System;

public class Cooldown
{
    private readonly float _duration;
    private float? _lastUseTime;   // null means never used (ready)

    public Cooldown(float duration)
    {
        if (duration < 0) throw new ArgumentOutOfRangeException(nameof(duration));
        _duration = duration;
        _lastUseTime = null;
    }

    public bool IsReady(float currentTime)
    {
        if (_lastUseTime == null) return true;
        return currentTime >= _lastUseTime.Value + _duration;
    }

    public bool TryUse(float currentTime)
    {
        if (!IsReady(currentTime)) return false;
        _lastUseTime = currentTime;
        return true;
    }

    public float Remaining(float currentTime)
    {
        if (_lastUseTime == null) return 0f;
        float readyAt = _lastUseTime.Value + _duration;
        float left = readyAt - currentTime;
        return left < 0f ? 0f : left;   // never negative
    }
}