using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewFlowerOpenPanel : MonoBehaviour
{
    [SerializeField] private GameObject Title;
    [SerializeField] private Image flowerImage;
    [SerializeField] private TextMeshProUGUI flowerNameText;
    [SerializeField] private GameObject collectionArea;
    [SerializeField] private Button continueButton;
    [SerializeField] private Image flowerIcon;

    private void OnEnable()
    {
        Title.transform.localScale = Vector3.zero;
        collectionArea.GetComponent<RectTransform>().anchoredPosition = new Vector3(-637, collectionArea.GetComponent<RectTransform>().anchoredPosition.y, 0);
        continueButton.gameObject.SetActive(false);
        flowerIcon.gameObject.SetActive(false);
    }
    public void SetFlowerData(Sprite flowerSprite, string flowerName)
    {
        flowerImage.sprite = flowerSprite;
        flowerNameText.text = flowerName;
        flowerIcon.sprite = flowerSprite;

        LeanTween.scale(Title, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack);

        SpawnFlowerIcon();
    }
    async void SpawnFlowerIcon()
    {
        flowerIcon.transform.localPosition = Vector3.zero;
        flowerIcon.transform.localScale = Vector3.one;
        flowerIcon.gameObject.SetActive(true);
        
        SoundManager.Instance.PlayNewFlowerOpenSound();
        LeanTween.moveX(collectionArea.GetComponent<RectTransform>(), -447, 1f).setEase(LeanTweenType.easeInOutBack);
        await Task.Delay(500); // Wait for 0.5 seconds before starting the animation

        LeanTween.move(flowerIcon.gameObject, collectionArea.transform.position, 1f).setEase(LeanTweenType.easeInOutBack).setOnComplete(() =>
        {
            continueButton.gameObject.SetActive(true);
            flowerIcon.gameObject.SetActive(false);
            LeanTween.scale(collectionArea, new Vector3(1.2f, 1.2f, 1.2f), 0.5f).setEasePunch();
        });
        LeanTween.scale(flowerIcon.gameObject, Vector3.zero, 1f).setEase(LeanTweenType.linear);
    }

    
}
