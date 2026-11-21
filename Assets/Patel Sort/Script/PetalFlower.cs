
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(Image))]
public class PetalFlower : MonoBehaviour, IPointerClickHandler
{
    public FlowerColorId colorId;
    public FlowerColorId hiddenColorId;
    [HideInInspector] public Branch currentColumn;
    private FlowerAmbientAnimation flowerAmbientAnimation;
    [Space(10)]
    [Header("Seçim efekti")]

    [SerializeField] private GameObject outline;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite selectedSprite;
    public ParticleSystem flowerFallEffect;
    [SerializeField] private ParticleSystem sleepEffect;
    [SerializeField] private Color particleColor;
    [Space(10)]
    [Header("Referances")]
    [SerializeField] private Image image;
    [SerializeField] private Image idleImage;
    [SerializeField] private Image sleepImage;
    [SerializeField] private Image selectedImage;
    public Animator greenPlantAnimation;
    public RectTransform Rect { get; private set; }
    public CanvasGroup CanvasGroup { get; private set; }

    [Space(10)]
    [Header("Settings")]
    public bool isSelectedFlower = false;
    public bool IsMoveLocked = false;
    private void Awake()
    {
        Rect = GetComponent<RectTransform>();
        CanvasGroup = GetComponent<CanvasGroup>();
        flowerAmbientAnimation = GetComponent<FlowerAmbientAnimation>();

         image = GetComponent<Image>();
        image.raycastTarget = true;

        SetSelected(false, true);

        
       
    }
    public void GetData(FlowerData flowerData)
    {
        idleImage.sprite = flowerData.IdleSprite;
        selectedImage.sprite = flowerData.SelectSprite;
        sleepImage.sprite= flowerData.SleepSprite;

        particleColor = flowerData.ParticleColor;

        var main=flowerFallEffect.main;
        main.startColor=particleColor;

        var sleepMain=sleepEffect.main;
        sleepMain.startColor=particleColor;

        SetSelected(false);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (FlowerClickMoveController.Instance == null)
            return;

         FlowerClickMoveController.Instance.OnFlowerClicked(this);
       
    }

    public void SetSelected(bool selected, bool instant = false)
    {


        //if (outline != null)
        //    outline.SetActive(selected);
        LeanTween.cancel(selectedImage.gameObject);
        if (selected)
        {
            
            flowerFallEffect.Play();
            flowerAmbientAnimation.ChangeState(FlowerVisualState.Selected);
            //FlowerMoveUp();
        }
        else
        {
            flowerAmbientAnimation.ChangeState(FlowerVisualState.Idle);
            // CancelSelectImageAnimation();
        }

        idleImage.gameObject.SetActive(!selected);
        selectedImage.gameObject.SetActive(selected);
        isSelectedFlower = selected;
        
       
    }
    public void CancelSelectImageAnimation()
    {
        LeanTween.cancel(selectedImage.gameObject);
        selectedImage.transform.localPosition = new Vector3(0, 5, 0);
    }
    void FlowerMoveUp()
    {   
        float y = selectedImage.transform.localPosition.y;
        LeanTween.moveLocalY(selectedImage.gameObject, y + 50, 0.4f).setOnComplete(() =>
        {
            LeanTween.cancel(selectedImage.gameObject);
            y = selectedImage.transform.localPosition.y;
            LeanTween.moveLocalY(selectedImage.gameObject, y + -8f, 0.5f).setLoopPingPong();
        });
    }
    public void Complete()
    {
        idleImage.gameObject.SetActive(false);
        selectedImage.gameObject.SetActive(false);
        sleepImage.gameObject.SetActive(true);
        flowerAmbientAnimation.ChangeState(FlowerVisualState.Sleep);
    }
}
