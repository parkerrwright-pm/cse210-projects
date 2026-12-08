using System;

public class Swimming : Activity
{
    private int _laps;

    public Swimming(DateTime date, int minutes, int laps)
        : base(date, minutes)
    {
        if (laps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(laps));
        }

        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 0.031;
    }

    public override double GetSpeed()
    {
        return GetDistance() / Minutes * 60;
    }

    public override double GetPace()
    {
        return Minutes / GetDistance();
    }
}