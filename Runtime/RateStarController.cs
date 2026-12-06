using UnityEngine;

public class RateStarController : MonoBehaviour
{
    [SerializeField] private GameObject emptyStar;
    [SerializeField] private GameObject fullStar;
    private RateUsController rateUsController;
    private int rateNumber;

    public void Init(RateUsController controller, int rate)
    {
        rateUsController = controller;
        rateNumber = rate;
    }

    public void SetFullStar()
    {
        fullStar.SetActive(true);
        emptyStar.SetActive(false);
    }

    public void SetEmptyStar()
    {
        emptyStar.SetActive(true);
        fullStar.SetActive(false);
    }

    public void Select()
    {
        rateUsController.SetRate(rateNumber);
    }
}
