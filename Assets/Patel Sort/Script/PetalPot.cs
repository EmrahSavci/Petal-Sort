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
    // Aynı saksıya giren dört çiçek yalnızca bir çıkış animasyonu başlatmalıdır.
    private bool isLeaving;
    private bool isReserved;
    public bool CanCollect => gameObject.activeInHierarchy && !isLeaving && !isReserved;

    // Aynı saksıya eşzamanlı iki farklı dalın gönderilmesini önleriz.
    public bool TryReserve()
    {
        if (!CanCollect) return false;
        isReserved = true;
        return true;
    }
    public void ReleaseReservation() { isReserved = false; }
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
        // Yeniden gösterilen saksı tekrar kapanabilir hale gelir.
        isLeaving = false;
        isReserved = false;
        gameObject.SetActive(true);
        float potXpos = state == PotPositionState.Left ? -120 : state == PotPositionState.Right ? 120 : 0;
        gameObject.transform.localPosition = new Vector3(potXpos, -30, 0);
        PotPositionState = state;
        LeanTween.moveLocalY(gameObject, -300, 0.5f).setEaseOutBack();
    }
    public void HidePot()
    {
        // Her çiçeğin varış çağrısında aynı saksı için ikinci tween oluşturulmasını önleriz.
        if (isLeaving) return;
        isLeaving = true;
        LeanTween.moveLocalY(gameObject, 0, 1f).setEaseInBack().setOnComplete(() =>
        {

            GetComponentInParent<PetalPotManager>().RemoveCompletedPot(this);
            gameObject.SetActive(false);
        });
    }
}
