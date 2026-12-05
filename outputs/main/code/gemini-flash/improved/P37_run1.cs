using System;

public class Cooldown
{
    private readonly float _duration;
    private float _lastUseTime;
    private bool _hasBeenUsed;

    public Cooldown(float duration)
    {
        if (duration < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration cannot be negative.");
        }
        _duration = duration;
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
        if (!IsReady(currentTime))
        {
            return false;
        }

        _lastUseTime = currentTime;
        _hasBeenUsed = true;
        return true;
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