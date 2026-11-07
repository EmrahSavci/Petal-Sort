using UnityEngine;
using UnityEngine.UI;

public class PetalPot : MonoBehaviour
{
    public PetalPotDataSO potData;
    [SerializeField] private Image potImage;
    public RectTransform PotMovePosition;
    public RectTransform PotInPosition;
    public FlowerColorId FlowerColorId;
    public PotPositionState PotPositionState;
    public void SetPotData(FlowerColorId colorId)
    {
        foreach (PotData pot in potData.potDatas)
        {
            if (colorId == pot.ColorId)
            {
                potImage.sprite = pot.PotSprite;
                FlowerColorId = colorId;
            }
        }
    }
    public void ShowPot(PotPositionState state)
    {
        gameObject.SetActive(true);
        float potXpos = state == PotPositionState.Left ? -120 : state == PotPositionState.Right ? 120 : 0;
        gameObject.transform.localPosition = new Vector3(potXpos, -30, 0);
        LeanTween.moveLocalY(gameObject, -300, 0.5f).setEaseOutBack();
    }
    public void HidePot()
    {

        LeanTween.moveLocalY(gameObject, 0, 1f).setEaseInBack().setOnComplete(() =>
        {

            GetComponentInParent<PetalPotManager>().RemoveCompletedPot(this);
            gameObject.SetActive(false);
        });
    }
}
