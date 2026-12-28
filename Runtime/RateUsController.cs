using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class RateUsController : Page
{
    public const string PageName = "RateUs";
    public const string ShowEvent = "RateUsShowEvent";
    public const string ConfirmEvent = "RateUsConfirmEvent";
    public const string RateEvent = "RateUsRateEvent";
    private const float ResetDelay = 0.2f;

    public static Action StoreRate;
    public static string SaveKey = "RateUs";

    private static RateUsConfigs configs;
    private static int? levelOverride;
    private static bool? ratedOverride;
    private static RateUsData ratedData;
    private static string dataKey;

    [SerializeField] private List<RateStarController> rateStars;
    public Button confirm;
    public Button plus;
    public Button mines;
    private readonly RateStars stars = new RateStars();

    public int Rate => stars.Rate;

    public static RateUsConfigs Configs
    {
        get
        {
            if (configs == null)
            {
                configs = Resources.Load<RateUsConfigs>(RateUsConfigs.ResourceName);
                if (configs == null)
                    configs = ScriptableObject.CreateInstance<RateUsConfigs>();
            }

            return configs;
        }
    }

    public static int RateUsLevel => levelOverride ?? Configs.rateUsLevel;

    public static bool IsRated => ratedOverride ?? LoadData().rated;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        StoreRate = null;
        configs = null;
        levelOverride = null;
        ratedOverride = null;
        ratedData = null;
        dataKey = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadConfigs()
    {
        _ = Configs;
    }

    public static void UseRateUsLevel(int? level)
    {
        levelOverride = level;
    }

    public static void UseRated(bool? rated)
    {
        ratedOverride = rated;
    }

    public static void SetRated(bool rated)
    {
        if (ratedOverride.HasValue)
        {
            ratedOverride = rated;
            return;
        }

        ratedData = new RateUsData { rated = rated };
        dataKey = SaveKey;
        SaveManager.Save(SaveKey, ratedData);
    }

    public static void MigrateRated(bool oldRated)
    {
        if (oldRated && !IsRated)
            SetRated(true);
    }

    private static RateUsData LoadData()
    {
        if (ratedData == null || dataKey != SaveKey)
        {
            ratedData = SaveManager.Load<RateUsData>(SaveKey) ?? new RateUsData();
            dataKey = SaveKey;
        }

        return ratedData;
    }

    public static RateUsController GetActive()
    {
        return PageManager.Instance != null ? PageManager.Instance.GetPageByName(PageName) as RateUsController : null;
    }

    public static string GetShowValue(object data)
    {
        return data is int level ? "Level" + level : "Popup";
    }

    protected override void SetPageEvents()
    {
    }

    protected override void SetPageProperty()
    {
    }

    protected override void ShowPage(object data = null)
    {
        EventManager.Instance.SendGlobalEvent(ShowEvent, null);
        if (AnalyticsManager.Instance != null)
            AnalyticsManager.Instance.SendAnalyticEvent("RateUs", "Show", GetShowValue(data));
        Init();
    }

    private async void Init()
    {
        for (int i = 0; i < RateStars.FullRate; i++)
        {
            rateStars[i].Init(this, i + 1);
        }

        await Task.Delay(TimeSpan.FromSeconds(ResetDelay));
        if (this == null)
        {
            return;
        }

        SetRate(0);
    }

    public void SetRate(int rateNumber)
    {
        stars.Set(rateNumber);
        for (int i = 0; i < RateStars.FullRate; i++)
        {
            if (i < stars.Rate)
            {
                rateStars[i].SetFullStar();
            }
            else
            {
                rateStars[i].SetEmptyStar();
            }
        }

        confirm.interactable = stars.CanConfirm;
        mines.interactable = stars.CanMinus;
        plus.interactable = stars.CanPlus;
    }

    public void Plus()
    {
        SetRate(stars.Rate + 1);
    }

    public void Minus()
    {
        SetRate(stars.Rate - 1);
    }

    public void SelectStar(int star)
    {
        rateStars[star - 1].Select();
    }

    public void Confirm()
    {
        SetRated(true);
        EventManager.Instance.SendGlobalEvent(ConfirmEvent, stars.Rate);
        if (AnalyticsManager.Instance != null)
            AnalyticsManager.Instance.SendAnalyticEvent("RateUs", "Star", stars.Rate.ToString());
        bool opensStore = stars.OpensStore(Configs.storeRate);
        PageManager.Instance.BackToLastPage();
        if (opensStore)
        {
            EventManager.Instance.SendGlobalEvent(RateEvent, null);
            OpenStoreRating();
        }
    }

    private static void OpenStoreRating()
    {
        if (StoreRate != null)
        {
            StoreRate();
            return;
        }

        MarketplaceManager.Instance.GetCurrentMarketplace()?.Rate();
    }

    protected override void HidePage(object data = null)
    {
    }
}
