using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterBase : MonoBehaviour
{
    [Header("Referances")]

    public bool isClickableButton = false;
    public Button boosterButton;
    // public Image buttonImage;

    public Sprite boosterSprite;
    public GameObject passiveSprite;
    public GameObject activeSprite;
    public GameObject closeSprite;
    public TextMeshProUGUI boosterCountText;

    public GameObject boosterCountTextArea;
    public GameObject boosterMoneyarea;
    public GameObject boosterOpenLevelArea;

    public TextMeshProUGUI boosterOpenLevelText;
    [Space(10)]
    [Header("Settings")]
    public int boosterCount;
    public int boosterBuyMoneyAmount = 100;
    public int boosterOpenLevelIndex = 1;
    public bool isBoosterOpen = false;
    public string boosterDataKey;

   
    [Header("Purchase Panel")]
    public BoosterBuyPanel purchasePanel;
    public string purchaseTitle;
    [TextArea] public string purchaseDescription;
    public bool isPurchased;
    // Returns true when this click is handled by the purchase flow.
    protected bool OpenPurchaseIfEmpty()
    {
        if (boosterCount > 0) return false;
        if (purchasePanel != null && isPurchased) purchasePanel.Show(this);
        return true;
    }

    public void AddPurchasedBooster()
    {
        boosterCount = Mathf.Max(0, PlayerPrefs.GetInt(boosterDataKey, boosterCount)) + 1;
        PlayerPrefs.SetInt(boosterDataKey, boosterCount);
        PlayerPrefs.Save();
        BoosterData();
    }

    public virtual void BoosterData()
    {
        boosterCount = PlayerPrefs.GetInt(boosterDataKey, boosterCount);
        // Yeni ve mevcut oyunculara öğretici için bir ek hak yalnızca bir kez verilir.
        string bonusKey = "Tutorial.Booster." + boosterDataKey + ".Bonus";
        if (!PlayerPrefs.HasKey(bonusKey))
        {
            boosterCount++;
            PlayerPrefs.SetInt(boosterDataKey, boosterCount);
            PlayerPrefs.SetInt(bonusKey, 1);
            PlayerPrefs.Save();
        }
        if (boosterCountText != null) boosterCountText.text = boosterCount.ToString();
        if(boosterOpenLevelIndex>GameData.LevelIndex)
        {
            if (boosterOpenLevelText != null) boosterOpenLevelText.text = $"Lvl {boosterOpenLevelIndex}";
            if(activeSprite != null) activeSprite.SetActive(false);
            if (passiveSprite != null) passiveSprite.SetActive(false);
            if(closeSprite != null) closeSprite.SetActive(false);
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(true);
            isClickableButton = false;
            isPurchased = false;
            return;
        }
        
        if (boosterCount <= 0)
        {
            if (activeSprite != null) activeSprite.SetActive(false);
            if (passiveSprite != null) passiveSprite.SetActive(true);
            if (closeSprite != null) closeSprite.SetActive(false);
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(false);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(true);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
            isClickableButton = false;
            isPurchased = true;
        }
            
        else
        {
            if (activeSprite != null) activeSprite.SetActive(true);
            if (passiveSprite != null) passiveSprite.SetActive(false);
            if (closeSprite != null) closeSprite.SetActive(false);
            if (boosterCountTextArea != null) boosterCountTextArea.SetActive(true);
            if (boosterMoneyarea != null) boosterMoneyarea.SetActive(false);
            if (boosterOpenLevelArea != null) boosterOpenLevelArea.SetActive(false);
            isClickableButton = true;
            isPurchased = false;
        }
        // Açılış tanıtımını artık el ile gerçek kullanım gösteren öğretici yönetir.
            
    }
}
