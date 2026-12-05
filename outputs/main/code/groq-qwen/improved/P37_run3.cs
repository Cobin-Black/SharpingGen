using System;

public class Cooldown
{
    private readonly float _duration;
    private bool _ready = true;
    private float _lastUseTime;

    public Cooldown(float duration)
    {
        if (duration < 0) throw new ArgumentOutOfRangeException(nameof(duration));
        _duration = duration;
        _ready = true;
        _lastUseTime = 0;   // irrelevant while _ready is true
    }

    public bool IsReady(float currentTime)
    {
        if (_ready) return true;
        return currentTime >= _lastUseTime + _duration;
    }

    public bool TryUse(float currentTime)
    {
        if (!IsReady(currentTime)) return false;
        _ready = false;
        _lastUseTime = currentTime;
        return true;
    }

    public float Remaining(float currentTime)
    {
        if (_ready) return 0f;
        float left = (_lastUseTime + _duration) - currentTime;
        return left < 0 ? 0f : left;
    }
}