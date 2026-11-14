using UnityEngine;
using UnityEngine.UI;

public class BoosterAddColumn : BoosterBase,IBooster
{
    [SerializeField] private BoosterCutColumn cutBooster;
    public void UseBooster()
    {
        if (OpenPurchaseIfEmpty() || !isClickableButton)
            return;

        if (boosterCount<=0 || !isClickableButton || PetalLevelLoader.Instance == null || !PetalLevelLoader.Instance.CanAddExtraColumn) return;

        
        boosterCount--;


        PetalLevelLoader.Instance.AddExtraColumn();

        PlayerPrefs.SetInt(boosterDataKey, boosterCount);

        GetBoosterData();

        cutBooster.ActiveCutBooster();
    }

    void Start()
    {
        

        boosterButton.onClick.AddListener(UseBooster);

        GetBoosterData();
        
    }
   public  void GetBoosterData()
    {
       BoosterData();


    }

    public override void BoosterData()
    {
        base.BoosterData();
        bool hasSpace = PetalLevelLoader.Instance == null || PetalLevelLoader.Instance.CanAddExtraColumn;
        if (boosterButton != null) boosterButton.interactable = hasSpace;
        if (!hasSpace)
        {
            isClickableButton = false;
            if (activeSprite != null) activeSprite.SetActive(false);
            if (passiveSprite != null) passiveSprite.SetActive(true);
            if (closeSprite != null) closeSprite.SetActive(true);
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);

        }
    }
}
