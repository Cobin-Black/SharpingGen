using System;

public class Cooldown
{
    private readonly float _duration;
    private float _lastUseTime = float.NegativeInfinity;

    public Cooldown(float duration)
    {
        if (duration < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration cannot be negative.");
        }
        
        _duration = duration;
    }

    public bool IsReady(float currentTime)
    {
        return currentTime >= _lastUseTime + _duration;
    }

    public bool TryUse(float currentTime)
    {
        if (IsReady(currentTime))
        {
            _lastUseTime = currentTime;
            return true;
        }

        return false;
    }

    public float Remaining(float currentTime)
    {
        if (IsReady(currentTime))
        {
            return 0f;
        }

        return Math.Max(0f, (_lastUseTime + _duration) - currentTime);
    }
}