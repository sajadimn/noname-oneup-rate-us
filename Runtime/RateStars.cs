using System;

public class RateStars
{
    public const int FullRate = 5;

    public int Rate { get; private set; }

    public bool CanConfirm => Rate > 0;

    public bool CanMinus => Rate > 0;

    public bool CanPlus => Rate < FullRate;

    public bool OpensStore(int storeRate)
    {
        return CanConfirm && Rate >= storeRate;
    }

    public void Set(int rate)
    {
        Rate = Math.Max(0, Math.Min(FullRate, rate));
    }

    public void Plus()
    {
        Set(Rate + 1);
    }

    public void Minus()
    {
        Set(Rate - 1);
    }
}
