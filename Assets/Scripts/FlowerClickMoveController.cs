using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;


public class FlowerClickMoveController : MonoBehaviour
{
    public static FlowerClickMoveController Instance { get; private set; }

    [Header("Canvas")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform dragLayer;

    [Header("Animasyon ayarları")]
    [SerializeField] private float exitUpDuration = 0.08f;
    [SerializeField] private float curveDuration = 0.35f;
    [SerializeField] private float dropDuration = 0.16f;
    [SerializeField] private float delayBetweenFlowers = 0.06f;
    [SerializeField] private float curveHeight = 180f;

    // DEGISIKLIK: Yatay dalda her cicek kendi bulundugu noktadan yukari kalkar.
    // Bu degerler dragLayer'in Canvas yerel birimi cinsindendir.
    [Header("Yatay dal - cicek gecis yolu")]
    [SerializeField, Min(0f)] private float sourceLiftHeight = 100f;
    [SerializeField, Min(0f)] private float targetApproachHeight = 35f;

    [Header("Column tamamlanma animasyonu")]
    [SerializeField] private float completeExitDuration = 0.08f;
    [SerializeField] private float completeCurveDuration = 0.28f;
    [SerializeField] private float completeEnterDuration = 0.12f;
    [SerializeField] private float completeDelayBetweenFlowers = 0.04f;
    [SerializeField] private float completeCurveHeight = 120f;
    [SerializeField] private float completeScaleOutDuration = 0.08f;

    private Camera uiCamera;

    private Branch selectedSourceColumn;
   public  Branch _sourceColumn;
    private List<PetalFlower> selectedGroup;
   
    // Yalnızca taşımaya katılan iki dal kilitlenir; diğer dallar oynanabilir kalır.
    private readonly HashSet<Branch> movingColumns = new HashSet<Branch>();
    private readonly HashSet<Branch> collectingColumns = new HashSet<Branch>();
    private int collectionVersion;
    public bool IsAnimating => movingColumns.Count > 0;
    public bool IsColumnBusy(Branch column) => column != null && movingColumns.Contains(column);


    [Header("Flower Sprite Database")]
    [SerializeField] private FlowerSpriteDatabase flowerSpriteDatabase;

    [Header("Gray çiçek açılınca dönüşeceği renk")]
    [SerializeField] private FlowerColorId grayUnlockColor = FlowerColorId.Blue;

    [Space(15)]
    [Header("Boosters Buttons")]

    [Header("Back Goto")]
    public BoosterBackMove backMoveButton;

    [SerializeField] private List<PetalFlower> selectedItems;
    [SerializeField] private Branch previousColumn;
    [SerializeField] private bool isFlowerBackMove;

    [Header("Mix Booster")]
    public bool isMixActive = false;
    public Action OnMixBooster;
    // Serbest oynanıştaki dokunmalar, bekleme süresini sıfırlayıp pasif ipucunu kapatır.
    public event Action PlayerInteracted;
    public void DeselectFlowers() => ClearSelection();

    
    [Header("Cut Booster")]
    public bool isCutActive = false;
    public bool isHaveEmptyColumn = false;
    private Branch cutSourceColumn;
    private List<PetalFlower> cutSelectedGroup;

    [SerializeField] private PetalPotManager potManager;
    public Action OnCutBooster;
    public Action<FlowerColorId> OnBranchBrushOpen;
    void OnEnable()
    {
        potManager.OnPotCompleted += ControlNewPotColor;
    }
    void OnDisable()
    {
        potManager.OnPotCompleted -= ControlNewPotColor;
    }
    private void Awake()
    {
        Instance = this;

        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            uiCamera = null;
        else
            uiCamera = canvas.worldCamera;
    }
    private void Start()
    {
       
    }
    public void OnFlowerClicked(PetalFlower clickedFlower)
    {
        PlayerInteracted?.Invoke();
        if (clickedFlower == null || clickedFlower.currentColumn == null || clickedFlower.currentColumn.IsBusy)
            return;
        if (isCutActive)
        {
            HandleCutFlowerClick(clickedFlower);
            return;
        }
        if (isMixActive)
        {
            ClearSelection();

            isMixActive = false;

            clickedFlower.currentColumn.MixFlowersInColumn();
            OnMixBooster?.Invoke();
            return;
        }
        // Bir grup seçiliyken başka column içindeki çiçeğe tıklanırsa,
        // o çiçeğin bulunduğu column hedef kabul edilir.
        if (selectedGroup != null && selectedSourceColumn != null)
        {
            if (clickedFlower.currentColumn != selectedSourceColumn)
            {
                TryMoveSelectedGroupTo(clickedFlower.currentColumn);
                SelectFlowerGroup(clickedFlower);//hedef columda çiçek üzerine tıklanırsa Yeni çiçek seçimi yapılır.
                return;
            }
        }

        SelectFlowerGroup(clickedFlower);
    }

    public void OnColumnClicked(Branch clickedColumn)
    {
        PlayerInteracted?.Invoke();
        if (clickedColumn == null || clickedColumn.IsBusy)
            return;

        
        
        if (isCutActive)
        {
            if (cutSelectedGroup == null || cutSourceColumn == null)
            {
                Debug.Log("Önce kesilecek çiçeği seç.");
                return;
            }

            TryMoveCutGroupTo(clickedColumn);

            return;
        }
        // Normal seçimde column'un herhangi bir yerine basmak üstteki renk grubunu seçer.
        // Grup zaten seçiliyse mevcut hedefe taşıma davranışı aynen devam eder.
        if (selectedGroup == null || selectedSourceColumn == null)
        {
            SelectFlowerGroup(clickedColumn.GetTopFlower());
            return;
        }
        // DEGISIKLIK: Geri alma icin hedef Branch, asagida basarili hamlede kaydedilir.
        // Burada yazilirsa dolu hedef cicegine tiklayinca bilgide uyumsuzluk olabilir.
        TryMoveSelectedGroupTo(clickedColumn);
    }

    private void SelectFlowerGroup(PetalFlower clickedFlower)
    {
        // Alt çiçeğe tıklansa da normal seçim daima column'un en üstünden başlar.
        // Makas kendi HandleCutFlowerClick akışını kullandığı için kesim noktası değişmez.
        // Başarılı taşıma başladıysa hedefte ikinci bir seçim oluşturmamayı da sağlar.
        if (clickedFlower == null || clickedFlower.currentColumn == null || clickedFlower.currentColumn.IsBusy
            || clickedFlower.currentColumn.IsCompleted)
            return;

        clickedFlower = clickedFlower.currentColumn.GetTopFlower();
        if (clickedFlower == null)
            return;

        // DEGISIKLIK: Undo bilgisi burada sifirlanmaz; selectedItems son GERCEK
        // tasinan grubu saklar. Yeni bir secim yapmak geri almayi bozmaz.
        //Seçili çiçek tekrar tıklanırsa seçim iptal edilir.
        if (clickedFlower.isSelectedFlower)
        {
            ClearSelection();
            return;
        }

        // Yeni bir çiçek seçildiğinde önceki seçim iptal edilir.
        ClearSelectionVisual();

        Branch sourceColumn = clickedFlower.currentColumn;

        List<PetalFlower> group = sourceColumn.GetSelectedGroupFromTopFlower(clickedFlower);

        if (group == null || group.Count == 0)
            return;

        selectedSourceColumn = sourceColumn;
        selectedGroup = group;

        // DEGISIKLIK: previousColumn ve selectedItems artik yalnizca basarili
        // transferde kaydedilir. Secim yapmak onceki geri alma kaydini degistirmez.
        foreach (PetalFlower flower in selectedGroup)
        {
            flower.SetSelected(true);
        }
        SoundManager.Instance.PlayFlowerSelectSound();
        Vibration.VibratePop();
    }

    //Çiçekleri geri alma işlemi
    public void BackMoveFlower()
    {
        // DEGISIKLIK: Bos/eksik hamlede NullReference olmasin ve animasyon tekrar baslamasin.
        if (!CanUndoLastMove())
            return;

        // DEGISIKLIK: Geri alma icin de ayni yukari cik + curve + slot animasyonu kullanilir.
        // Listenin kopyasi sonraki secimlerin onceki hamleyi degistirmesini engeller.
        List<PetalFlower> undoGroup = new List<PetalFlower>(selectedItems);
        // DEGISIKLIK: Undo'ya basildiginda yeni secili olan baska bir dal varsa
        // onun secim isaretleri kaldirilir; geri alma eski hamleyi kullanir.
        ClearSelectionVisual();
        selectedGroup = null;
        selectedSourceColumn = null;
        isFlowerBackMove = false;
        if (backMoveButton != null)
            backMoveButton.Clickable(false);

        StartCoroutine(MoveGroupRoutine(previousColumn, _sourceColumn, undoGroup));
    }

    private bool CanUndoLastMove()
    {
        // Eşzamanlı hamlelerin bitiş sırası değişse de yalnızca son başlayan normal hamle geri alınır.
        if (!isFlowerBackMove || IsAnimating || previousColumn == null || _sourceColumn == null
            || previousColumn.IsCompleted || _sourceColumn.IsCompleted || previousColumn.IsBusy || _sourceColumn.IsBusy
            || selectedItems == null || selectedItems.Count == 0 || _sourceColumn.FreeSpace < selectedItems.Count)
            return false;
        foreach (var flower in selectedItems)
            if (flower == null || flower.currentColumn != previousColumn || !previousColumn.Flowers.Contains(flower))
                return false;
        return true;
    }

    public void RefreshUndoState()
    {
        if (backMoveButton != null) backMoveButton.Clickable(CanUndoLastMove());
    }

    public void InvalidateUndo()
    {
        isFlowerBackMove = false;
        RefreshUndoState();
    }
    #region Cut Booster
    private void HandleCutFlowerClick(PetalFlower clickedFlower)
    {
        Branch column = clickedFlower.currentColumn;

        if (column == null)
            return;

        // Henüz kesilecek grup seçilmediyse
        if (cutSelectedGroup == null)
        {
            List<PetalFlower> group =
                column.GetCutGroupFromFlower(clickedFlower);

            if (group == null || group.Count == 0)
            {
                Debug.Log("Bu noktadan column kesilemez.");

                // İstersen yanlış seçim sesi:
                 SoundManager.Instance.PlayWrongColumnSound();

                return;
            }

            cutSourceColumn = column;
            cutSelectedGroup = group;

            foreach (PetalFlower flower in cutSelectedGroup)
            {
                flower.SetSelected(true);
            }

            Debug.Log(
                $"Kesilecek çiçek sayısı: {cutSelectedGroup.Count}"
            );

            SoundManager.Instance.PlayFlowerSelectSound();

            return;
        }


        // Kesilecek grup zaten seçiliyken
        // başka dolu column'daki çiçeğe basılırsa
        // hedef olarak kabul etmiyoruz.
        if (column != cutSourceColumn)
        {
            Debug.Log("Kesilen çiçekler sadece boş sarmaşığa taşınabilir.");

             SoundManager.Instance.PlayWrongColumnSound();
        }
    }
    public void ActivateCutBooster()
    {
        if (IsAnimating)
            return;

        ClearSelection();

        // Mix açıksa kapat.
        isMixActive = false;

        cutSourceColumn = null;
        cutSelectedGroup = null;

        isCutActive = true;

        Debug.Log("Cut Booster aktif. Kesmek istediğin çiçeği seç.");
    }
    private void TryMoveCutGroupTo(Branch targetColumn)
    {
        if (targetColumn == null)
            return;

        if (cutSourceColumn == null)
            return;

        if (cutSourceColumn.IsBusy || targetColumn.IsBusy || targetColumn.IsCompleted
            || targetColumn.IsHaveBrush || targetColumn.IsAddBranchPanel)
            return;

        if (cutSelectedGroup == null || cutSelectedGroup.Count == 0)
            return;


        // Aynı column olamaz.
        if (targetColumn == cutSourceColumn)
        {
            Debug.Log("Aynı column hedef seçilemez.");
            SoundManager.Instance.PlayWrongColumnSound();
            return;
        }


        // Yalnızca tamamen boş column.
        if (targetColumn.FlowerCount > 0)
        {
            Debug.Log("Makas ile kesilen grup sadece boş column'a taşınabilir.");

             SoundManager.Instance.PlayWrongColumnSound();

            return;
        }


        // İstersen yalnızca gerçek boş sarmaşıklara izin ver.
        if (!targetColumn.isEmptyColumn)
        {
            Debug.Log("Bu column Cut Booster hedefi değil.");
            SoundManager.Instance.PlayWrongColumnSound();
            return;
        }


        // Grup hedefe sığmalı.
        if (targetColumn.FreeSpace < cutSelectedGroup.Count)
        {
            Debug.Log(
                $"Boş yer yetersiz. Gerekli: {cutSelectedGroup.Count}, " +
                $"Mevcut: {targetColumn.FreeSpace}"
            );
            SoundManager.Instance.PlayWrongColumnSound();
            return;
        }


        Branch sourceColumn = cutSourceColumn;

        List<PetalFlower> group =
            new List<PetalFlower>(cutSelectedGroup);


        // Seçim görsellerini kaldır.
        foreach (PetalFlower flower in group)
        {
            flower.SetSelected(false);
        }


        cutSelectedGroup = null;
        cutSourceColumn = null;

        isCutActive = false;


        // Normal Undo state'ine karışmasın.
        isFlowerBackMove = false;

        if (backMoveButton != null)
            backMoveButton.Clickable(false);


        StartCoroutine(
            MoveGroupRoutine(
                sourceColumn,
                targetColumn,
                group
            )
        );


        // Booster UI güncellensin.
        OnCutBooster?.Invoke();
    }
    #endregion
    private void TryMoveSelectedGroupTo(Branch targetColumn)
    {
        if (targetColumn == null || selectedSourceColumn == null || targetColumn.IsBusy || selectedSourceColumn.IsBusy)
            return;

        if (targetColumn == selectedSourceColumn)
        {
            ClearSelection();
            return;
        }

        int moveCount = targetColumn.GetAcceptableMoveCount(selectedGroup);

        if (moveCount <= 0)
        {
            Debug.Log("Bu column'a çiçek taşınamaz.");
            SoundManager.Instance.PlayWrongColumnSound();
            ClearSelection();
            return;
        }

        // Eğer 5 çiçek seçili ama hedefte 4 boş yer varsa,
        // en üstten 4 çiçek gider, en alttaki 1 çiçek kaynakta kalır.
        List<PetalFlower> moveGroup = selectedGroup.GetRange(
            selectedGroup.Count - moveCount,
            moveCount
        );
        //PetalLevelLoader.Instance.OnMove?.Invoke(moveGroup.Count);
        // DEGISIKLIK: Geri alma sadece gercekten hareket eden cicekleri hatirlar.
        // Hedefte yer azsa secilen grubun tamami degil alt listesi hareket eder.
        _sourceColumn = selectedSourceColumn;
        previousColumn = targetColumn;
        if (selectedItems == null)
            selectedItems = new List<PetalFlower>();
        selectedItems.Clear();
        selectedItems.AddRange(moveGroup);

        ClearSelectionVisual();

        selectedGroup = null;
        selectedSourceColumn = null;

        isFlowerBackMove = true;
        StartCoroutine(MoveGroupRoutine(_sourceColumn, targetColumn, moveGroup));
    }

    private IEnumerator MoveGroupRoutine(
        Branch sourceColumn,
        Branch targetColumn,
        List<PetalFlower> moveGroupBottomToTop)
    {
        if (sourceColumn == null || targetColumn == null || sourceColumn == targetColumn
            || sourceColumn.IsBusy || targetColumn.IsBusy)
            yield break;

        // Hedefin bütün boş slotları iniş bitene kadar bu hamleye aittir.
        // Böylece ikinci kaynak aynı dala gönderim yapamaz ve kapasite aşılamaz.
        movingColumns.Add(sourceColumn);
        movingColumns.Add(targetColumn);
        RefreshUndoState();
        try
        {
            int targetStartIndex = targetColumn.FlowerCount;
            sourceColumn.RemoveGroup(moveGroupBottomToTop);
            sourceColumn.Arrange(true);

            // DEGISIKLIK: Flowers listesi ekranda soldan saga (mantiksal alttan uste) siralidir.
            // Reverse() cicekleri capraz hedefe gonderiyordu; soldan saga sirayi koruyoruz.
            int completedCount = 0;
            for (int i = 0; i < moveGroupBottomToTop.Count; i++)
            {
                PetalFlower flower = moveGroupBottomToTop[i];
                flower.SetSelected(true);
               // flower.CancelSelectImageAnimation();
                // DEGISIKLIK: Bos hedef dalin 0, 1, 2... slotlarina sirayla gider.
                // Kismen dolu hedefte ise ilk bos slottan devam eder.
                int targetSlotIndex = targetStartIndex + i;
                Vector3 finalWorldPosition = targetColumn.GetSlotWorldPosition(targetSlotIndex);

                StartCoroutine(MoveSingleFlowerRoutine(
                    flower,
                    finalWorldPosition,
                    targetColumn,
                    targetSlotIndex,
                    () => completedCount++
                ));

                // DEGISIKLIK: Her cicek biraz gecikmeli yola cikar; ilk cicegi beklemez.
                yield return new WaitForSeconds(delayBetweenFlowers);
            }

            yield return new WaitUntil(() => completedCount >= moveGroupBottomToTop.Count);

            // Mevcut gri/buz ve saksida tamamlanma mekanigi aynen korunur.
            yield return sourceColumn.RevealExposedTop();

            if (targetColumn.IsFullAndSameColor(moveGroupBottomToTop[0]))
            {
                CompleteColumnRoutine(targetColumn);
            }
            PetalLevelLoader.Instance.ControllEmptyColumn();
        }
        finally
        {
            movingColumns.Remove(sourceColumn);
            movingColumns.Remove(targetColumn);
            RefreshUndoState();
        }
    }
    public void ControlNewPotColor()
    {
        // Saksisi olmayan ilk dal, arkasindaki eslesen dallarin kontrolunu engellemez.
        foreach (var column in new List<Branch>(PetalLevelLoader.Instance.sceneColumns))
        {
            if (column != null && column.IsSleep && column.Flowers.Count > 0
                && !collectingColumns.Contains(column) && column.IsFullAndSameColor(column.Flowers[0])
                && PetalPotManager.Instance.GetCompletedPot(column.Flowers[0].colorId) != null)
                CompleteColumnRoutine(column);
        }
    }
    private async void CompleteColumnRoutine(Branch column)
    {
        if (column == null || column.IsHaveBrush || column.IsAddBranchPanel
            || column.Flowers.Count == 0 || collectingColumns.Contains(column)) return;
        var color = column.Flowers[0].colorId;
        if (!column.IsFullAndSameColor(column.Flowers[0])) return;
        var targetPot = PetalPotManager.Instance.GetCompletedPot(color);
        if (targetPot == null || !targetPot.TryReserve())
        {
            // Saksi gelene kadar dortlu kilitli kalir; brush sayaci henuz ilerlemez.
            if (!column.IsSleep)
            {
                column.SetCompleted(false);
                foreach (var flower in column.Flowers) flower.Complete();
            }
            return;
        }
        collectingColumns.Add(column);
        // Ucus oncesindeki kisa beklemede de dortlu daldan tekrar secilemez.
        if (!column.IsSleep) column.SetCompleted(false);
        int version = collectionVersion;
        var flowers = column.GetAllFlowersBottomToTopCopy();
        flowers.Reverse();
        int completedCount = 0;
        try
        {
            await UniTask.Delay(500);
            foreach (var flower in flowers)
            {
                // Level degisirse eski gecikmis ucuslari yeni oyuna tasimayiz.
                if (this == null || version != collectionVersion || column == null || targetPot == null) return;
                StartCoroutine(MoveFlowerToPot(flower, targetPot,
                    () => { completedCount++; Vibration.VibratePop(); SoundManager.Instance.PlayFlowerCollectSound(); }));
                await UniTask.Delay((int)(completeDelayBetweenFlowers * 1000));
            }
            if (this == null || version != collectionVersion || column == null || targetPot == null) return;
            column.RemoveGroup(flowers);
            column.SetCompleted(true);
            RefreshUndoState();
            await UniTask.WaitUntil(() => this == null || version != collectionVersion
                || targetPot == null || completedCount >= flowers.Count);
            if (this == null || version != collectionVersion || targetPot == null) return;
            PetalLevelLoader.Instance.ControllEmptyColumn();
            // Hedef saksiya ulasan her dortlu icin yalnizca bir kez sayariz.
            OnBranchBrushOpen?.Invoke(color);
        }
        finally
        {
            collectingColumns.Remove(column);
            if (targetPot != null) targetPot.ReleaseReservation();
        }
    }
    private IEnumerator MoveFlowerToPot(
        PetalFlower flower,
        PetalPot targetPot,
        System.Action onComplete)
    {
        LeanTween.cancel(flower.gameObject);
        Vector3 startScale = flower.Rect.localScale;
        flower.CanvasGroup.blocksRaycasts = false;
        flower.SetSelected(true, true);
        
        flower.Rect.SetParent(dragLayer, true);
        flower.Rect.SetAsLastSibling();
        flower.GetComponent<FlowerMotionTrail>()?.BeginTrail(dragLayer);
        Vector2 exitLocal = WorldToDragLayerLocal(targetPot.PotMovePosition.position);
        Vector2 potEnterLocal = WorldToDragLayerLocal(targetPot.PotInPosition.position);
        // 1) Çiçek önce saksı giriş noktasına çıksın.
        yield return MoveLocalLine(
            flower.Rect,
            exitLocal,
            completeExitDuration,
            LeanTweenType.easeOutSine
        );
        flower.SetSelected(false, true);
        // 2) Saksının içine insin.
        yield return MoveLocalLine(
            flower.Rect,
            potEnterLocal,
            completeEnterDuration,
            LeanTweenType.easeInSine
        );
        flower.GetComponent<FlowerMotionTrail>()?.EndTrail();
        flower.Rect.SetParent(targetPot.transform, true);
        flower.Rect.position = targetPot.PotInPosition.position;
        
            yield return ScaleOutFlower(flower.Rect, completeScaleOutDuration);
            flower.gameObject.SetActive(false);
            SoundManager.Instance.PlayFlowerDropSound();
        
        flower.CanvasGroup.blocksRaycasts = true;
        targetPot.HidePot();
        onComplete?.Invoke();
    }
    private IEnumerator MoveCompletedFlowerIntoCupRoutine(
        PetalFlower flower,
        Branch column,
        System.Action onComplete)
    {
        LeanTween.cancel(flower.gameObject);

        Vector3 startScale = flower.Rect.localScale;

        flower.CanvasGroup.blocksRaycasts = false;
        flower.SetSelected(false, true);

        flower.Rect.SetParent(dragLayer, true);
        flower.Rect.SetAsLastSibling();
        flower.GetComponent<FlowerMotionTrail>()?.BeginTrail(dragLayer);

        Vector2 exitLocal = WorldToDragLayerLocal(column.MovePointWorldPosition);
        Vector2 cupEnterLocal = WorldToDragLayerLocal(column.CupEnterWorldPosition);
        Vector2 cupInsideLocal = WorldToDragLayerLocal(column.CupInsideWorldPosition);

        // 1) Çiçek önce column ucuna çıksın.
        yield return MoveLocalLine(
            flower.Rect,
            exitLocal,
            completeExitDuration,
            LeanTweenType.easeOutSine
        );

        // 2) Curve ile saksı ağzına gitsin.
        yield return MoveLocalCurve(
            flower.Rect,
            exitLocal,
            completeCurveDuration,
            completeCurveHeight
        );

        // 3) Saksının içine insin.
        yield return MoveLocalLine(
            flower.Rect,
            cupInsideLocal,
            completeEnterDuration,
            LeanTweenType.easeInSine
        );

        flower.GetComponent<FlowerMotionTrail>()?.EndTrail();
        flower.Rect.SetParent(column.CupInsideContainer, true);
        flower.Rect.position = column.CupInsideWorldPosition;

        if (column.HideFlowersAfterComplete)
        {
            yield return ScaleOutFlower(flower.Rect, completeScaleOutDuration);
            flower.gameObject.SetActive(false);
            SoundManager.Instance.PlayFlowerDropSound();
        }
        //else
        //{
        //    flower.Rect.localScale = startScale;
        //}

        flower.CanvasGroup.blocksRaycasts = true;

        onComplete?.Invoke();
    }

    private IEnumerator ScaleOutFlower(RectTransform rect, float duration)
    {
        bool completed = false;

        Vector3 startScale = rect.localScale;

        LeanTween.scale(rect.gameObject, Vector3.zero, duration)
            
            .setOnComplete(() =>
            {
                completed = true;
            });

        yield return new WaitUntil(() => completed);

        rect.localScale = startScale;
    }
    // DEGISIKLIK: Daldan dala geciste artik ortak movePoint'i kullanmiyoruz.
    // Gercek yol: cicegin kendi konumu -> dikey kalkis -> kavisli ucus -> bos slot.
    private IEnumerator MoveSingleFlowerRoutine(
        PetalFlower flower,
        Vector3 finalWorldPosition,
        Branch targetColumn,
        int targetSlotIndex,
        System.Action onComplete)
    {
        LeanTween.cancel(flower.gameObject);
        flower.CanvasGroup.blocksRaycasts = false;

        // DEGISIKLIK: World konumu korunarak tasima katmanina alinir.
        // animasyon fonksiyonlari anchoredPosition yerine dragLayer-local -> world
        // kullandigindan farkli anchor/pivot ayarlarinda da kayma olusmaz.
        flower.Rect.SetParent(dragLayer, true);
        flower.Rect.SetAsLastSibling();
        flower.GetComponent<FlowerMotionTrail>()?.BeginTrail(dragLayer);

        Vector2 startLocal = WorldToDragLayerLocal(flower.Rect.position);
        Vector2 exitLocal = startLocal + Vector2.up * sourceLiftHeight;
        Vector2 targetLocal = WorldToDragLayerLocal(finalWorldPosition);
        Vector2 approachLocal = targetLocal + Vector2.up * targetApproachHeight;

        // 1) KIRMIZI OK: Her cicek bulundugu x hizasinda once yukari cikar.
        yield return MoveDragLayerLine(
            flower.Rect, startLocal, exitLocal, exitUpDuration, LeanTweenType.easeOutSine);

        // 2) MAVI OK: Cicek bir Bezier kavisi izleyerek kendi hedef slotunun ustune gider.
        yield return MoveDragLayerCurve(
            flower.Rect, exitLocal, approachLocal, curveDuration, curveHeight);

        // 3) Hedef dalin yapraklari arasindaki kesin slot noktasina inis.
        yield return MoveDragLayerLine(
            flower.Rect, approachLocal, targetLocal, dropDuration, LeanTweenType.easeInOutSine);

        flower.GetComponent<FlowerMotionTrail>()?.EndTrail();

        // DEGISIKLIK: Gelen ciceklerin Tween bitis sirasi degisse de Branch mantiksal
        // sirasini slot numarasina gore korur. Boyut/ekran orani fark etmez.
        targetColumn.AttachFlowerAtSlotWithoutArrange(flower, targetSlotIndex);

        flower.CanvasGroup.blocksRaycasts = true;
        flower.SetSelected(false);
        onComplete?.Invoke();
        Vibration.VibratePop();
    }

    // DEGISIKLIK: UI RectTransform'u aninda oldugu konumdan hedefe tasir.
    // dragLayer.TransformPoint local koordinati dogrudan world'e donusturur.
    // Bu sayede RectTransform anchor/parent farklarindan dogan kaymalar engellenir.
    private IEnumerator MoveDragLayerLine(
        RectTransform rect, Vector2 from, Vector2 to,
        float duration, LeanTweenType easeType)
    {
        bool completed = false;
        SoundManager.Instance.PlayFlowerMoveSound();
        rect.position = dragLayer.TransformPoint(new Vector3(from.x, from.y, 0f));

        LeanTween.value(rect.gameObject, 0f, 1f, Mathf.Max(0.001f, duration))
            .setEase(easeType)
            .setOnUpdate((float t) =>
            {
                Vector2 p = Vector2.LerpUnclamped(from, to, t);
                rect.position = dragLayer.TransformPoint(new Vector3(p.x, p.y, 0f));
            })
            .setOnComplete(() =>
            {
                rect.position = dragLayer.TransformPoint(new Vector3(to.x, to.y, 0f));
                completed = true;
            });

        yield return new WaitUntil(() => completed);
    }

    // DEGISIKLIK: Iki kontrol noktali Cubic Bezier; kalkis yukari, varis
    // hedef slotun ustunden olur. Ust/alt satir ve sag/sol dal kombinasyonlarinda calisir.
    private IEnumerator MoveDragLayerCurve(
        RectTransform rect, Vector2 from, Vector2 to, float duration, float height)
    {
        bool completed = false;
        Vector2 distance = to - from;
        Vector2 p1 = from + new Vector2(distance.x * 0.30f, height * 0.20f);
        Vector2 p2 = to + new Vector2(-distance.x * 0.30f, height * 0.70f);

        SoundManager.Instance.PlayFlowerSwapSound();

        LeanTween.value(rect.gameObject, 0f, 1f, Mathf.Max(0.001f, duration))
            .setEase(LeanTweenType.easeInOutSine)
            .setOnUpdate((float t) =>
            {
                float u = 1f - t;
                Vector2 p = (u * u * u) * from +
                            (3f * u * u * t) * p1 +
                            (3f * u * t * t) * p2 +
                            (t * t * t) * to;
                rect.position = dragLayer.TransformPoint(new Vector3(p.x, p.y, 0f));
            })
            .setOnComplete(() =>
            {
                rect.position = dragLayer.TransformPoint(new Vector3(to.x, to.y, 0f));
                completed = true;
            });

        yield return new WaitUntil(() => completed);
    }

    private IEnumerator MoveLocalLine(
        RectTransform rect,
        Vector2 targetLocalPosition,
        float duration,
        LeanTweenType easeType)
    {
        bool completed = false;

        Vector2 startPosition = rect.anchoredPosition;
        SoundManager.Instance.PlayFlowerMoveSound();
        LeanTween.value(rect.gameObject, 0f, 1f, duration)
            .setEase(easeType)
            .setOnUpdate((float t) =>
            {
                rect.anchoredPosition = Vector2.Lerp(
                    startPosition,
                    targetLocalPosition,
                    t
                );
            })
            .setOnComplete(() =>
            {
                completed = true;
            });

        yield return new WaitUntil(() => completed);
    }

    public IEnumerator MoveLocalCurve(
        RectTransform rect,
        Vector2 targetLocalPosition,
        float duration,
        float height)
    {
        bool completed = false;

        Vector2 startPosition = rect.anchoredPosition;

        Vector2 controlPosition =
            (startPosition + targetLocalPosition) * 0.5f + Vector2.up * height;

        SoundManager.Instance.PlayFlowerSwapSound();

        LeanTween.value(rect.gameObject, 0f, 1f, duration)
            .setEase(LeanTweenType.easeInOutSine)
            .setOnUpdate((float t) =>
            {
                rect.anchoredPosition = QuadraticBezier(
                    startPosition,
                    controlPosition,
                    targetLocalPosition,
                    t
                );
            })
            .setOnComplete(() =>
            {
                completed = true;
            });

        yield return new WaitUntil(() => completed);
    }

    private Vector2 QuadraticBezier(Vector2 p0, Vector2 p1, Vector2 p2, float t)
    {
        float oneMinusT = 1f - t;

        return oneMinusT * oneMinusT * p0 +
               2f * oneMinusT * t * p1 +
               t * t * p2;
    }

    //Mix booster özelliği için
    public IEnumerator MoveLocalSideCurve(
    RectTransform rect,
    Vector2 targetLocalPosition,
    float duration,
    float sideOffset,
    bool horizontal = false)
    {
        var motionTrail = rect.GetComponent<FlowerMotionTrail>();
        motionTrail?.BeginTrail((RectTransform)rect.parent);
        bool completed = false;

        Vector2 startPosition = rect.anchoredPosition;

        // Başlangıç ve hedefin orta noktası
        Vector2 middlePoint = (startPosition + targetLocalPosition) * 0.5f;

        // Petal Sort yatay hareketinde dikey kavis kullanır; eski dikey oyunun çağrıları korunur.
        Vector2 controlPosition = middlePoint + (horizontal ? Vector2.up : Vector2.right) * sideOffset;

        LeanTween.value(rect.gameObject, 0f, 1f, duration)
            .setEase(LeanTweenType.easeInOutSine)
            .setOnUpdate((float t) =>
            {
                rect.anchoredPosition = QuadraticBezier(
                    startPosition,
                    controlPosition,
                    targetLocalPosition,
                    t
                );
            })
            .setOnComplete(() =>
            {
                rect.anchoredPosition = targetLocalPosition;
                completed = true;
                SoundManager.Instance.PlayFlowerSwapSound();
            });

        yield return new WaitUntil(() => completed);
        motionTrail?.EndTrail();
    }
    private Vector2 WorldToDragLayerLocal(Vector3 worldPosition)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(
            uiCamera,
            worldPosition
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragLayer,
            screenPoint,
            uiCamera,
            out Vector2 localPoint
        );

        return localPoint;
    }

    public void ResetForLevel()
    {
        collectionVersion++;
        collectingColumns.Clear();
        StopAllCoroutines();
        ClearSelection();
        movingColumns.Clear();
        // Level yenilenirken uçuş katmanındaki eski çiçekler ve tween'leri de temizlenir.
        foreach (var flower in dragLayer.GetComponentsInChildren<PetalFlower>(true))
        {
            LeanTween.cancel(flower.gameObject);
            flower.gameObject.SetActive(false);
            Destroy(flower.gameObject);
        }
        isFlowerBackMove = false;
        isMixActive = false;
        isCutActive = false;
        cutSourceColumn = null;
        cutSelectedGroup = null;
        previousColumn = null;
        _sourceColumn = null;
        if (selectedItems != null) selectedItems.Clear();
        if (backMoveButton != null) backMoveButton.Clickable(false);
    }

    private void ClearSelection()
    {
        ClearSelectionVisual();

        selectedGroup = null;
        selectedSourceColumn = null;
        Vibration.VibratePop();
    }

    private void ClearSelectionVisual()
    {
        if (selectedGroup == null)
            return;

        foreach (PetalFlower flower in selectedGroup)
        {
            if (flower != null)
                flower.SetSelected(false);
        }
        Vibration.VibratePop();
    }
}
