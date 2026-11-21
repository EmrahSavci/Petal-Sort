using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FlowerCard : MonoBehaviour
{
    [SerializeField] private Image cardImage;
    [SerializeField] private Sprite openCardSprite;
    [SerializeField] private Sprite closeCardSprite;
    [SerializeField] private Image flowerImage;
    [SerializeField] private TextMeshProUGUI flowerNameText;
    [SerializeField] private Button selectButton;
    [SerializeField] private GameObject selectedFlower;
    [SerializeField] private GameObject lockedFlower;
    public int flowerIndex;
    public bool isOpenFlower;

    private void Start()
    {
        selectButton.onClick.AddListener(() => SetFlower());
    }
    public void SetFlowerInfo(int openFlowerCount,int _flowerIndex)
    {
        if (_flowerIndex >= 13) return;

        flowerIndex = _flowerIndex;
        flowerNameText.text= FlowerOpenManager.Instance.GetFlowerOpenSprite(flowerIndex).name;
        if (openFlowerCount>flowerIndex)
        {
            cardImage.sprite = openCardSprite;
            selectButton.gameObject.SetActive(true);
            selectedFlower.gameObject.SetActive(false);
            lockedFlower.gameObject.SetActive(false);
            isOpenFlower = true;
            flowerImage.sprite = FlowerOpenManager.Instance.GetFlowerOpenSprite(flowerIndex);
        }
        else if(openFlowerCount==flowerIndex)
        {
            cardImage.sprite = openCardSprite;
            selectButton.gameObject.SetActive(false);
            selectedFlower.gameObject.SetActive(true);
            lockedFlower.gameObject.SetActive(false);
            isOpenFlower = true;
            flowerImage.sprite = FlowerOpenManager.Instance.GetFlowerOpenSprite(flowerIndex);
        }
        else
        {
            cardImage.sprite = closeCardSprite;
            selectButton.gameObject.SetActive(false);
            selectedFlower.gameObject.SetActive(false);
            lockedFlower.gameObject.SetActive(true);
            isOpenFlower = false;
            flowerImage.sprite = FlowerOpenManager.Instance.GetFlowerSilhouetteSprite(flowerIndex);
        }
    }
    public void SetFlower()
    {
        GameData.SetFlowerSelected(flowerIndex);
    }
}
