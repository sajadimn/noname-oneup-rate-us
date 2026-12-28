using UnityEngine;

public class RateUsConfigs : ScriptableObject
{
    public const string ResourceName = "RateUsConfigs";

    public int rateUsLevel = 24;
    [Range(1, RateStars.FullRate)] public int storeRate = RateStars.FullRate;
}
