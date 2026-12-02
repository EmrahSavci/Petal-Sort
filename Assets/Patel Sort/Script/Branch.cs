using Cysharp.Threading.Tasks;
using GoogleMobileAds.Api;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Branch : MonoBehaviour,IPointerClickHandler
{
    [Header("Çiçeklerin durduğu parent")]
    [SerializeField] private RectTransform flowerContainer;
    [SerializeField] private Image flowerIvyImage;
    [SerializeField] private GameObject flowerLeafs;
    // DEGISIKLIK: Dallar yatay oldugundan Inspector'da slotlari SOLDAN SAGA siralayin.
    // Eski degisken adi diger scriptlere uyum icin korunuyor.
    [Header("Yatay dal slotlari: soldan saga (0, 1, 2, ...)")]
    [SerializeField] private RectTransform[] slotsBottomToTop;
    [SerializeField] private float arrangeDuration = 0.12f;
    [Header("Column üst giriş/çıkış noktası")]
    [SerializeField] private RectTransform movePoint;

    [Header("Tamamlanınca saksıya giriş noktaları")]
    [SerializeField] private RectTransform cupEnterPoint;
    [SerializeField] private RectTransform cupInsidePoint;
    [SerializeField] private RectTransform cupInsideContainer;

    [Header("Tamamlanınca")]
    [SerializeField] private bool hideFlowersAfterComplete = true;
    public FlowerColorId targetColor;

    public List<PetalFlower> Flowers = new List<PetalFlower>();

    public int Capacity => slotsBottomToTop.Length;
    public int FlowerCount => Flowers.Count;
    public int FreeSpace => Capacity - FlowerCount;
    public int firsFlowerCount = 0;
    public RectTransform FlowerContainer => flowerContainer;
    
    public RectTransform CupInsideContainer => cupInsideContainer != null ? cupInsideContainer : flowerContainer;
    public bool IsCompleted { get; private set; }
    public bool IsSleep = false;
    public bool HideFlowersAfterComplete => hideFlowersAfterComplete;
    public bool isEmptyColumn = false;
    public bool IsHaveBrush => brushOpenData != null && brushOpenData.isHaveBrush && !brushOpened;
    // Öğretici sayacı değiştirmez; yalnızca gerçek kilit koşulunu ve ilerlemeyi okur.
    public BranchBrushData BrushRequirement => brushOpenData;
    public int BrushCollectionsRemaining => brushOpenFlowerCount;
    public bool IsAddBranchPanel;
    [Header("Mix Animation")]
    [SerializeField] private float mixDuration = 0.55f;
    [SerializeField] private float mixCurveWidth = 180f;
    [SerializeField] private float mixDelay = 0.1f;

    private bool isMixing;
    // Karıştırılan veya taşımanın kaynak/hedefi olan dal yeni hamle kabul etmez.
    public bool IsBusy => isMixing || (FlowerClickMoveController.Instance != null
        && FlowerClickMoveController.Instance.IsColumnBusy(this));
    private FlowerDataSO loadedFlowerDatabase;

    [Header("Brush References")]
    [SerializeField] private GameObject brushParent;
    [SerializeField] private GameObject[] brushes;
    [SerializeField] private ParticleSystem[] brushLeaves;

    [SerializeField] private int brushOpenFlowerCount;

    [SerializeField] private GameObject brushOpenInfoArea;
    [SerializeField] private Image brushOpenFlowerImage;
    [SerializeField] private TextMeshProUGUI brushOpenFlowerCountText;
    [SerializeField] private Button addBranchPanel;
    [SerializeField] private BranchBrushData brushOpenData;
    private FlowerClickMoveController brushEventSource;
    private bool brushOpened;

    private void OnEnable() => SubscribeBrushEvent();
    private void OnDisable() => UnsubscribeBrushEvent();
    private void OnDestroy() => UnsubscribeBrushEvent();

    private void SubscribeBrushEvent()
    {
        UnsubscribeBrushEvent();
        if (!isActiveAndEnabled || !IsHaveBrush || brushOpenFlowerCount <= 0)
            return;
        brushEventSource = FlowerClickMoveController.Instance;
        if (brushEventSource != null)
            brushEventSource.OnBranchBrushOpen += SetBrushActive;
    }

    private void UnsubscribeBrushEvent()
    {
        // Use the original publisher even if the singleton has since changed.
        if (!ReferenceEquals(brushEventSource, null))
            brushEventSource.OnBranchBrushOpen -= SetBrushActive;
        brushEventSource = null;
    }
    public Vector3 MovePointWorldPosition
    {
        get
        {
            if (movePoint != null)
                return movePoint.position;

            if (slotsBottomToTop != null && slotsBottomToTop.Length > 0)
                return slotsBottomToTop[slotsBottomToTop.Length - 1].position;

            return transform.position;
        }
    }
   
    public Vector3 CupEnterWorldPosition
    {
        get
        {
            if (cupEnterPoint != null)
                return cupEnterPoint.position;

            return MovePointWorldPosition;
        }
    }

    public Vector3 CupInsideWorldPosition
    {
        get
        {
            if (cupInsidePoint != null)
                return cupInsidePoint.position;

            return CupEnterWorldPosition;
        }
    }
    public void LoadColumnData(
    PetalLevelData columnData,
    FlowerColorId hiddenColorId,
    PetalFlower flowerPrefab,
    FlowerDataSO spriteDatabase
   )
    {
        ClearColumn();
        loadedFlowerDatabase = spriteDatabase;
        gameObject.SetActive(true);

        if (columnData == null)
            return;
        brushOpenData = columnData.BrushData;
        IsAddBranchPanel = brushOpenData.isAddBranchPanel;


        for (int i = 0; i < columnData.flowersLeftToRight.Count; i++)
        {
            FlowerColorId colorId = columnData.flowersLeftToRight[i];
            if (colorId != FlowerColorId.Empty)
            {
                PetalFlower flower = Instantiate(flowerPrefab, slotsBottomToTop[i].anchoredPosition, Quaternion.identity, flowerContainer);
                flower.name = $"Flower_{colorId}_{i}";
                // YENI - Freeze bir renk degil kilittir; buz altinda asil renk/sprite gorunur.
                bool frozen = colorId == FlowerColorId.Freeze;
                // colorId = frozen ? columnData.GetFrozenFlowerColor(i) : colorId;
                flower.colorId = colorId;

                flower.currentColumn = this;
                flower.hiddenColorId = columnData.GetHiddenFlowerColor(i);

                Image image = flower.GetComponent<Image>();

                if (image != null && spriteDatabase != null)
                {
                    flower.GetData(spriteDatabase.GetData(colorId));
                }

                Flowers.Add(flower);
            }
            
        }

        //Get Cup Sprites from CupSpriteDataBase and set them to cupImage, cupFlowerImage, cupFrontImage, cupBackImage
        if (columnData.isEmptyColumn)
        {
            
            isEmptyColumn = true;
            FlowerClickMoveController.Instance.isHaveEmptyColumn = true;
        }
        if (IsHaveBrush)
        {
            brushParent.SetActive(true);
            
                if (brushOpenData.isSecretFlower && brushOpenData.collectSecretFlowerSprite != null)
                {
                    brushOpenFlowerImage.sprite = brushOpenData.collectSecretFlowerSprite;
                }
                else
                {
                    brushOpenFlowerImage.sprite = spriteDatabase.GetData(brushOpenData.brushOpenColors).IdleSprite;
                }
            

            brushOpenFlowerCount = brushOpenData.flowerCollectionCount;
            brushOpenFlowerCountText.text ="X"+ brushOpenFlowerCount.ToString();
            SubscribeBrushEvent();
        }
        else if (IsAddBranchPanel)
        {
            addBranchPanel.gameObject.SetActive(true);
            addBranchPanel.onClick.RemoveAllListeners();
            addBranchPanel.onClick.AddListener(() =>
            {
                if (AdMobRewarded.Instance != null && AdMobRewarded.Instance.IsReady)
                {
                    AdMobRewarded.Instance.TryShow(() =>
                    {
                        // Reklam sürerken level değişmişse eski dalı tekrar açmayız.
                        if (this != null && isActiveAndEnabled && IsAddBranchPanel) OpenEmptyBranch();
                    }, () => { });
                    
                }
                else
                {
                   AdMobRewarded.Instance.ShowNotReadyAdsPopUp();
                }
            });
        }
        Arrange(false);
    }
    public void SetBrushActive(FlowerColorId colorId)
    {
        if (this == null || !isActiveAndEnabled || !IsHaveBrush || brushOpenFlowerCount <= 0)
            return;
        if(brushOpenData.brushOpenColors==colorId || brushOpenData.isSecretFlower)
        {
           // brushParent.SetActive(true);
            brushOpenFlowerCount--;
            brushOpenFlowerCountText.text = "X" + brushOpenFlowerCount.ToString();
            Debug.Log("Branch Name: " + gameObject.name + ", Flower Count: " + brushOpenFlowerCount);
            if (brushOpenFlowerCount <= 0)
            {
                brushOpened = true;
                UnsubscribeBrushEvent();
                foreach (var leaf in brushLeaves)
                {
                    leaf.Play();
                }
                foreach (var brush in brushes)
                {
                  LeanTween.scale(brush, Vector3.zero, 0.5f).setEaseInBack().setOnComplete(() =>
                    {
                        if (brush != null) brush.SetActive(false);
                    });
                }
                
                brushOpenInfoArea.SetActive(false);
                SoundManager.Instance.PlayBranchBrushSound();
            }
           
        }
       
    }
    public void OpenEmptyBranch()
    {
        // Yinelenen ödül çağrısı aynı dalı ikinci kez açamaz veya listeye ekleyemez.
        if (!IsAddBranchPanel) return;
        isEmptyColumn = true;
        targetColor = FlowerColorId.Empty;
        IsAddBranchPanel = false;
        addBranchPanel.gameObject.SetActive(false);
        // Level yükleyicisi kilitli dalı zaten oluşturmuştur; mevcut kaydı koruruz.
        if (!PetalLevelLoader.Instance.sceneColumns.Contains(this))
            PetalLevelLoader.Instance.sceneColumns.Add(this);
        PetalLevelLoader.Instance.ControllEmptyColumn();
    }
    public void ClearColumn()
    {
        UnsubscribeBrushEvent();
        brushOpened = false;
        brushOpenFlowerCount = 0;
        Flowers.Clear();

        if (flowerContainer == null)
            return;

        for (int i = flowerContainer.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(flowerContainer.GetChild(i).gameObject);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsCompleted || IsHaveBrush || IsAddBranchPanel || IsBusy)
            return;

        if (FlowerClickMoveController.Instance == null)
            return;

        if (!FlowerClickMoveController.Instance.isMixActive)
            FlowerClickMoveController.Instance.OnColumnClicked(this);
        else
        {
            FlowerClickMoveController.Instance.isMixActive = false;
            MixFlowersInColumn();
        }
        Vibration.VibratePop();
    }

    public void InitFromContainer()
    {
        Flowers.Clear();

        if (flowerContainer == null)
        {
            Debug.LogError($"{name} için flowerContainer atanmamış.");
            return;
        }

        PetalFlower[] items = flowerContainer.GetComponentsInChildren<PetalFlower>(true);

        foreach (PetalFlower item in items)
        {
            item.currentColumn = this;
            Flowers.Add(item);
        }

        Flowers.Sort((a, b) => a.Rect.position.y.CompareTo(b.Rect.position.y));

        Arrange(false);
    }


    #region Mix Booster
    public void MixFlowersInColumn()
    {
        if (IsBusy || IsCompleted || IsHaveBrush || IsAddBranchPanel)
            return;

        if (Flowers == null || Flowers.Count <= 1)
            return;

        FlowerClickMoveController.Instance.InvalidateUndo();
        StartCoroutine(MixFlowersRoutine());

    }
    private IEnumerator MixFlowersRoutine()
    {
        isMixing = true;

        if (Flowers == null || Flowers.Count <= 1)
        {
            isMixing = false;
            yield break;
        }

        // Mantıksal sıralamayı tersine çevir.
        Flowers.Reverse();

        int completedCount = 0;

        // Animasyon sırasında tıklanamasın.
        foreach (PetalFlower flower in Flowers)
        {
            flower.CanvasGroup.blocksRaycasts = false;
        }

        for (int i = 0; i < Flowers.Count; i++)
        {
            PetalFlower flower = Flowers[i];

            Vector2 startPosition = flower.Rect.anchoredPosition;
            // Slot ve çiçek farklı parent/anchor kullanabilir; dünya hedefini çiçeğin kendi koordinatına çeviririz.
            Vector2 targetPosition = startPosition + (Vector2)flower.Rect.parent.InverseTransformVector(
                GetSlotWorldPosition(i) - flower.Rect.position);

            // Yatayda yer değiştiren çiftler, dalın üstünden ve altından kavis çizerek geçer.
            float sideOffset = targetPosition.x > startPosition.x ? mixCurveWidth : -mixCurveWidth;
            if ((targetPosition - startPosition).sqrMagnitude < .0001f)
            {
                // Ortadaki çiçek kendi yerinde kalıyorsa curve gerekmez.
                flower.Rect.anchoredPosition = targetPosition;
                completedCount++;
                continue;
            }
            SoundManager.Instance.PlayFlowerDropSound();
            StartCoroutine(
                MoveMixedFlowerCurve(
                    flower,
                    targetPosition,
                    sideOffset,
                    () => completedCount++
                )
            );

            yield return new WaitForSeconds(mixDelay);
        }

        yield return new WaitUntil(() => completedCount >= Flowers.Count);

        // Hierarchy sırasını da Flowers listesiyle eşitle.
        for (int i = 0; i < Flowers.Count; i++)
        {
            Flowers[i].Rect.SetSiblingIndex(i);
            Flowers[i].currentColumn = this;
            Flowers[i].CanvasGroup.blocksRaycasts = true;
        }

        // Animasyon sırasında dal ölçeği veya yerleşimi değiştiyse güncel yuvalara tam oturturuz.
        Arrange(false);

        // YENI - Karistirma sonrasinda aciga cikan gri/buzlu cicegi de cozer.
        yield return RevealExposedTop();
        isMixing = false;
        FlowerClickMoveController.Instance.RefreshUndoState();
    }
    private IEnumerator MoveMixedFlowerCurve(
    PetalFlower flower,
    Vector2 targetPosition,
    float sideOffset,
    System.Action onComplete)
    {
        yield return FlowerClickMoveController.Instance.MoveLocalSideCurve(
            flower.Rect,
            targetPosition,
            mixDuration,
            sideOffset,
            true
        );

        flower.Rect.anchoredPosition = targetPosition;

        onComplete?.Invoke();
    }

    #endregion
    #region Cut Booster
    public List<PetalFlower> GetCutGroupFromFlower(PetalFlower clickedFlower)
    {
        if (IsCompleted || IsHaveBrush || IsAddBranchPanel || IsBusy)
            return null;

        if (clickedFlower == null)
            return null;

        if (Flowers == null || Flowers.Count == 0)
            return null;

        int clickedIndex = Flowers.IndexOf(clickedFlower);

        if (clickedIndex < 0)
            return null;

        // En alttaki çiçekten kesmeye izin verme.
        // Çünkü bu durumda komple column taşınmış olur.
        if (clickedIndex == 0)
        {
            Debug.Log("Column en alttan kesilemez.");
            return null;
        }

        int count = Flowers.Count - clickedIndex;

        if (count <= 0)
            return null;

        // YENI - Makas, uzeri hala buzlu bir cicegi tasiya+rak kilidi atlayamaz.
        for (int i = clickedIndex; i < Flowers.Count; i++)
            if (Flowers[i].IsMoveLocked) return null;
        return Flowers.GetRange(clickedIndex, count);
    }
    #endregion
    public List<PetalFlower> GetSelectedGroupFromTopFlower(PetalFlower clickedFlower)
    {
        // Çiçek veya kod üzerinden seçim de brush/reklam kilidini atlayamaz.
        if (IsCompleted || IsHaveBrush || IsAddBranchPanel || IsBusy)
            return null;

        if (Flowers == null || Flowers.Count == 0)
            return null;

        int clickedIndex = Flowers.IndexOf(clickedFlower);

        if (clickedIndex < 0)
            return null;

        int topIndex = Flowers.Count - 1;



        if (clickedIndex != topIndex)
        {
            Debug.Log("Sadece en üstteki çiçek seçilebilir.");
            SoundManager.Instance.PlayWrongColumnSound();
            return null;
        }

        // YENI - Buzlu ust cicek animasyon tamamlanana kadar secilemez.
        if (clickedFlower.IsMoveLocked) return null;
        FlowerColorId selectedColor = clickedFlower.colorId;

        int startIndex = topIndex;

        for (int i = topIndex - 1; i >= 0; i--)
        {
            // YENI - Ayni renkte olsa bile alttaki buzlu cicek gruba katilmaz.
            if (!Flowers[i].IsMoveLocked && Flowers[i].colorId == selectedColor)
                startIndex = i;
            else
                break;
        }

        return Flowers.GetRange(startIndex, Flowers.Count - startIndex);
    }

    public bool CanAcceptColor(FlowerColorId colorId)
    {
        if (IsCompleted || IsHaveBrush || IsAddBranchPanel || IsBusy)
            return false;

        if (FreeSpace <= 0)
            return false;

        

        if (Flowers.Count == 0)
            return true;

        PetalFlower topFlower = Flowers[Flowers.Count - 1];

        // YENI - Kirilmakta olan buzun ustune yeni cicek birakilmaz.
        return !topFlower.IsMoveLocked && (topFlower.colorId == colorId || topFlower.colorId == FlowerColorId.Rainbow);
    }

    public int GetAcceptableMoveCount(List<PetalFlower> selectedGroup)
    {
        if (selectedGroup == null || selectedGroup.Count == 0)
            return 0;

        if (IsCompleted || IsHaveBrush || IsAddBranchPanel || IsBusy || FreeSpace <= 0) return 0;

        // YENI - Programatik tasimada da buz kilidi korunur.
        foreach (var item in selectedGroup) if (item == null || item.IsMoveLocked) return 0;
        FlowerColorId selectedColor = selectedGroup[0].colorId;
        if (selectedColor == FlowerColorId.Rainbow)
            return Mathf.Min(selectedGroup.Count, FreeSpace);

        foreach (PetalFlower flower in selectedGroup)
        {
            if (flower.colorId != selectedColor)
                return 0;
        }

        if (!CanAcceptColor(selectedColor))
            return 0;

        return Mathf.Min(selectedGroup.Count, FreeSpace);
    }

    public bool IsFullAndSameColor(PetalFlower flowerItem)
    {
        if (isEmptyColumn  || Flowers.Count == 0 || Flowers.Count != Capacity || flowerItem.colorId==FlowerColorId.Gray)
            return false;

       foreach(PetalFlower flower in Flowers)
        {
            if(flower.colorId!=flowerItem.colorId)
                return false;
        }
        
        return true;
    }

    public List<PetalFlower> GetAllFlowersBottomToTopCopy()
    {
        return new List<PetalFlower>(Flowers);
    }

    public void RemoveGroup(List<PetalFlower> group)
    {
        if (group == null)
            return;

        foreach (PetalFlower flower in group)
        {
            Flowers.Remove(flower);
        }
        if (Flowers.Count == 0)
        {
            targetColor = FlowerColorId.Empty;
            isEmptyColumn = true;
            if (IsCompleted == false)
                FlowerClickMoveController.Instance.isHaveEmptyColumn = true;
        }

    }

    public void AttachFlowerWithoutArrange(PetalFlower flower)
    {
        flower.currentColumn = this;
        flower.Rect.SetParent(flowerContainer, true);
        flower.Rect.SetAsLastSibling();

        if (!Flowers.Contains(flower))
            Flowers.Add(flower);
    }

    // DEGISIKLIK: Ayni anda ucan cicekler farkli karelerde hedefe ulasabilir.
    // Flowers listesine varis sirasi ile eklemek GetTopFlower()/tamamlanma mantigini bozar.
    // Gelen cicegi kesin hedef slota koyup butun listeyi slot pozisyonuna gore siralariz.
    public void AttachFlowerAtSlotWithoutArrange(PetalFlower flower, int targetSlotIndex)
    {
        flower.currentColumn = this;
        flower.Rect.SetParent(flowerContainer, true);
        flower.Rect.position = GetSlotWorldPosition(targetSlotIndex);

        if (!Flowers.Contains(flower))
        {
            Flowers.Add(flower);
            isEmptyColumn = false;
        }
            

        // DEGISIKLIK: Burada Arrange() cagirilmiyor; animation biten cicekleri
        // veya mevcut dal ciceklerini tekrar Tween'le oynatmiyoruz.
        Flowers.Sort((a, b) => FindNearestSlotIndex(a.Rect.position)
            .CompareTo(FindNearestSlotIndex(b.Rect.position)));

        for (int i = 0; i < Flowers.Count; i++)
            Flowers[i].Rect.SetSiblingIndex(i);
    }

    // DEGISIKLIK: Hedef slotu belirlerken sadece X eksenine bakmiyoruz;
    // dalin yukari/asagi veya saga/sola yerlesmesi sonucu degistirmez.
    private int FindNearestSlotIndex(Vector3 worldPosition)
    {
        int nearest = 0;
        float nearestDistance = float.PositiveInfinity;
        for (int i = 0; i < slotsBottomToTop.Length; i++)
        {
            float sqrDistance = (slotsBottomToTop[i].position - worldPosition).sqrMagnitude;
            if (sqrDistance < nearestDistance)
            {
                nearest = i;
                nearestDistance = sqrDistance;
            }
        }
        return nearest;
    }

    public Vector3 GetSlotWorldPosition(int index)
    {
        // DEGISIKLIK: Yatay dallarda index 0 soldaki ilk slot, son index sagdaki
        // son slottur (Inspector'daki slotsBottomToTop sirasi buna gore ayarlanmali).
        index = Mathf.Clamp(index, 0, slotsBottomToTop.Length - 1);
        return slotsBottomToTop[index].position;
    }

    public void SetCompleted(bool completed)
    {
        IsCompleted = true;
        IsSleep = true;
        Image image = GetComponent<Image>();

        if (image != null)
            image.raycastTarget = false;

       
        
        Vibration.VibratePeek();
        if (completed)
        {
            PetalLevelLoader.Instance.sceneColumns.Remove(this);
            LeanTween.value(flowerIvyImage.gameObject, 1f, 0f, 0.5f).setOnUpdate((float val) =>
            {
                flowerIvyImage.color = new UnityEngine.Color(1f, 1f, 1f, val);
            }).setOnComplete(() =>
            {
                flowerLeafs.SetActive(false);
                gameObject.SetActive(false);
            });
            SoundManager.Instance.PlayColumnCompleteSound();
        }
       

    }

    public void Arrange(bool animated)
    {
        for (int i = 0; i < Flowers.Count; i++)
        {
            if (i >= slotsBottomToTop.Length || Flowers[i]==null)
                return;

            PetalFlower flower = Flowers[i];

            flower.Rect.SetSiblingIndex(i);

            Vector3 targetPosition = slotsBottomToTop[i].position;

            if (animated)
            {
                StartCoroutine(MoveToSlot(flower.Rect, targetPosition));
            }
            else
            {
                flower.Rect.position = targetPosition;
            }
        }
    }

    private IEnumerator MoveToSlot(RectTransform rect, Vector3 targetWorldPosition)
    {
        Vector3 startPosition = rect.position;
        float timer = 0f;

        while (timer < arrangeDuration)
        {
            timer += Time.deltaTime;

            float t = timer / arrangeDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            rect.position = Vector3.Lerp(startPosition, targetWorldPosition, t);

            yield return null;
        }

        rect.position = targetWorldPosition;
    }

    // YENI - Normal tasima, makas ve mix ayni gri/buz acilma akisini kullanir.
    public IEnumerator RevealExposedTop()
    {
        var top = GetTopFlower();
        if (top == null) yield break;
        if (top.colorId == FlowerColorId.Gray)
        {
            TryChangeTopGrayFlowerColor(top.hiddenColorId, loadedFlowerDatabase);
            // Kaynak dal, gizli çiçeğin açılma animasyonu tamamlanınca yeniden seçilebilir.
            yield return new WaitForSecondsRealtime(.65f);
        }
    }

    #region Gray Flower Color Change
    public PetalFlower GetTopFlower()
    {
        if (Flowers == null || Flowers.Count == 0)
            return null;

        return Flowers[Flowers.Count - 1];
    }

    public FlowerColorId GetTopFlowerColor()
    {
        PetalFlower topFlower = GetTopFlower();

        if (topFlower == null)
            return FlowerColorId.Empty;

        return topFlower.colorId;
    }

    public async void TryChangeTopGrayFlowerColor(
        FlowerColorId newColorId,
        FlowerDataSO spriteDatabase)
    {
        PetalFlower topFlower = GetTopFlower();

        if (topFlower == null)
            return;

        if (topFlower.colorId != FlowerColorId.Gray)
            return;

        topFlower.colorId = newColorId;

        Image image = topFlower.GetComponent<Image>();
        topFlower.flowerFallEffect.Play();
        topFlower.greenPlantAnimation.enabled = true;
        topFlower.greenPlantAnimation.Play("OpenFlower");
        SoundManager.Instance.PlayGrayFlowerOpenSound();
        await UniTask.Delay(TimeSpan.FromSeconds(0.6f));
        if (this == null || topFlower == null) return;
        topFlower.greenPlantAnimation.enabled = false;
        if (image != null && spriteDatabase != null)
        {
            topFlower.GetData(spriteDatabase.GetData(newColorId));

            //image.sprite = spriteDatabase.GetData(newColorId).IdleSprite;
        }

       
    }
    #endregion
}
