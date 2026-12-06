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

    [SerializeField] private List<RateStarController> rateStars;
    public Button confirm;
    public Button plus;
    public Button mines;
    private readonly RateStars stars = new RateStars();

    public int Rate => stars.Rate;

    public static RateUsController GetActive()
    {
        return PageManager.Instance != null ? PageManager.Instance.GetPageByName(PageName) as RateUsController : null;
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
        EventManager.Instance.SendGlobalEvent(ConfirmEvent, stars.Rate);
        bool opensStore = stars.OpensStore;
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
