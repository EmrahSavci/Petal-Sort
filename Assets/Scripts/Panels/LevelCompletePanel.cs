using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    [SerializeField] private GameObject[] stars;
    [SerializeField] private GameObject radialEffect;
    [SerializeField] private GameObject lightEffect;

    [SerializeField] private GameObject rewardButton;

    [SerializeField] private GameObject mainMenuButton;
    [SerializeField] private GameObject nextButton;

    [Space(10)]
    [Header("New Flower References")]
    [SerializeField] private NewFlowerOpenPanel newFlowerPanel;
    [SerializeField] private Image newFlowerFillImage;
    [SerializeField] private Image newFlowerSilhouetteImage;
    [SerializeField] private TextMeshProUGUI percentText;
    bool isAnimationPlaying = false;
    private void OnEnable()
    {   
        ResetEffect();
        ShowEffect();
    }
    private void OnDisable()
    {
       ResetEffect();
    }
    private void ResetEffect()
    {
        radialEffect.transform.localScale = Vector3.zero;
        lightEffect.transform.localScale = Vector3.zero;
        for (int i = 0; i < stars.Length; i++)
            stars[i].transform.localScale = Vector3.zero;
       // rewardButton.transform.localScale = Vector3.zero;
        mainMenuButton.transform.localScale = Vector3.zero;
        //nextButton.transform.localScale = Vector3.zero;
    }
    async void ShowEffect()
    {
        LeanTween.scale(radialEffect, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setOnComplete(() =>
        {
            LeanTween.rotateAround(radialEffect, Vector3.forward,360, 5f).setLoopClamp().setLoopPingPong();
        });
        LeanTween.scale(lightEffect, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack);
        for (int i = 0; i < stars.Length; i++)
            LeanTween.scale(stars[i], Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setDelay(i * 0.4f);
            
        //LeanTween.scale(rewardButton, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setDelay(1f).setOnComplete(()=>
        //{
        //    LeanTween.scale(rewardButton, Vector3.one * 1.1f, 0.5f).setLoopPingPong();
        //});

        await UniTask.WaitUntil(() => isAnimationPlaying);
        rewardButton.SetActive(true);
        nextButton.SetActive(true);
       // LeanTween.scale(mainMenuButton, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setDelay(1.2f);
       // LeanTween.scale(nextButton, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack).setDelay(1.4f);
    }
    public async void ShowNewFlowerPanel(Sprite flowerSprite,Sprite flowerSilhouetteSprite,int levelIndex)
    {
        isAnimationPlaying = true;
        
        int currentPercent = ((Mathf.Max(1, levelIndex) - 1) % 10) * 10;
        
        percentText.text = "%" + currentPercent.ToString("0");
        newFlowerFillImage.fillAmount = currentPercent / 100f;
        
        newFlowerFillImage.sprite = flowerSprite;
        newFlowerSilhouetteImage.sprite = flowerSilhouetteSprite;
        await UniTask.Delay(1000);
        
        FillAnimation(currentPercent);

    }
    void FillAnimation(float currentPercent)
    {
        float targetPercent = currentPercent+10;
        
        LeanTween.value(gameObject, currentPercent, targetPercent, 1f).setOnUpdate((float val) =>
        {
            currentPercent = val;
            newFlowerFillImage.fillAmount = currentPercent/100f;
            percentText.text = "%"+(currentPercent).ToString("0");
        }).setDelay(0.5f).setOnComplete(async () =>
        {
            isAnimationPlaying = false;
            if (targetPercent >=100)
            {
                await UniTask.Delay(1000);
                gameObject.SetActive(false);
                newFlowerPanel.gameObject.SetActive(true);
                newFlowerPanel.GetComponent<Animator>().Play("Open");
                newFlowerPanel.SetFlowerData(flowerSprite: FlowerOpenManager.Instance.GetFlowerOpenSprite(GameData.GetFlowerIndex()), flowerName: FlowerOpenManager.Instance.GetFlowerOpenSprite(GameData.GetFlowerIndex()).name);
                GameData.SetFlowerIndex(GameData.GetFlowerIndex() + 1);
            }
            else
            {
                newFlowerPanel.gameObject.SetActive(false);
            }
        });
    }
}
