using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed class FirstGameTutorial : MonoBehaviour
{
    [SerializeField] private PetalLevelDataSO tutorialLevel;
    [SerializeField] private GameObject overlay;
    [SerializeField] private Button tapTarget;
    [SerializeField] private Image hand;
    [SerializeField] private Sprite[] handFrames;
    [SerializeField] private TextMeshProUGUI instruction;
    [SerializeField] private int[] sourceColumns = { 0, 2, 1, 3 };
    [SerializeField] private int[] targetColumns = { 3, 0, 2, 1 };
    private PetalLevelLoader loader;
    private LevelFlow flow;
    private int step;
    private bool choosingTarget, waiting;
    private Transform focus;
    private Canvas canvas;
    private float frameTime;
    private RectTransform tapRect;
    private Vector2 flowerTapSize;
    // Toplanan dallar loader listesinden silinse de tutorialın dal sırası değişmez.
    private Branch[] branches;
    // Saksı değişim olayını sayarak uçuş ve saksı animasyonlarının bitmesini bekleriz.
    private PetalPotManager potManager;
    private int collectedPots;
    private readonly Vector3[] columnCorners = new Vector3[4];
    public bool IsActive { get; private set; }
    public bool ShouldStart => tutorialLevel != null && !GameData.TutorialCompleted;

    // Inspector menüsünden yalnızca tutorial kaydını siler; sonraki oyunda öğretici tekrar açılır.
    [ContextMenu("Reset Tutorial Progress")]
    private void ResetTutorialProgress()
    {
        PlayerPrefs.DeleteKey(GameData.TutorialCompletedKey);
        PlayerPrefs.Save();
    }

    private void Awake()
    {
        canvas = overlay.GetComponentInParent<Canvas>();
        tapRect = tapTarget.GetComponent<RectTransform>();
        flowerTapSize = tapRect.sizeDelta;
        // Parmak ve yazı, dokunma butonunun önünde raycast yakalamamalıdır.
        hand.raycastTarget = false;
        instruction.raycastTarget = false;
        tapTarget.onClick.AddListener(OnTap);
    }
    private void OnDestroy() { if (tapTarget != null) tapTarget.onClick.RemoveListener(OnTap); }
    public void Begin(PetalLevelLoader levelLoader, LevelFlow levelFlow)
    {
        Cancel(); loader = levelLoader; flow = levelFlow;
        IsActive = true; step = 0; choosingTarget = waiting = false;
        // Kampanya yerine dört dallı ayrı öğretici verisini yükleriz.
        loader.LoadTutorial(tutorialLevel);
        branches = loader.ActiveColumns.ToArray();
        // Her dolan saksı yerine yenisi geldikten sonra sonraki adıma geçilir.
        potManager = PetalPotManager.Instance;
        collectedPots = 0;
        potManager.OnPotCompleted += OnPotCollected;
        // Yalnızca gösterilen noktaya dokunulabilmesi için katmanı en öne alırız.
        overlay.transform.SetAsLastSibling();
        overlay.SetActive(true);
        SetPrompt();
    }
    public void Cancel()
    {
        StopAllCoroutines(); IsActive = false; focus = null;
        // Menüye dönüldüğünde eski tutorial yeni levelın saksı olaylarını dinlemez.
        if (potManager != null) potManager.OnPotCompleted -= OnPotCollected;
        potManager = null;
        branches = null;
        if (overlay != null) overlay.SetActive(false);
    }
    // Bu olay çiçekler saksıya girdikten ve saksı değişimi tamamlandıktan sonra gelir.
    private void OnPotCollected() { collectedPots++; }
    private void OnDisable() { Cancel(); }
    private void SetPrompt()
    {
        if (step >= sourceColumns.Length) return;
        // İndeksleri küçülen aktif liste yerine başlangıçta saklanan dalları kullanırız.
        var source = branches[sourceColumns[step]];
        var target = branches[targetColumns[step]];
        focus = choosingTarget ? target.FlowerContainer : source.GetTopFlower()?.transform;
        instruction.text = choosingTarget ? (step == 0 ? "Tap the empty branch" : "Tap the matching branch") : "Tap the flower at the end of the branch";
        instruction.text += "\n" + (step + 1) + " / " + sourceColumns.Length;
        hand.gameObject.SetActive(true); tapTarget.interactable = true;
    }
    private void LateUpdate()
    {
        if (!IsActive || waiting || focus == null) return;
        var rect = (RectTransform)overlay.transform;
        var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        // Hedef seçiminde parmak ilk boş çiçek yuvasını, kaynakta açık uçtaki çiçeği gösterir.
        Vector3 focusPosition = choosingTarget
            ? branches[targetColumns[step]].GetSlotWorldPosition(branches[targetColumns[step]].FlowerCount)
            : focus.position;
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(camera, focusPosition);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, camera, out var point);
        if (choosingTarget)
        {
            // Dalın ekran sınırlarını çevirerek farklı Canvas ölçeklerinde doğru dokunma alanını buluruz.
            var columnRect = (RectTransform)branches[targetColumns[step]].transform;
            columnRect.GetWorldCorners(columnCorners);
            Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            for (int i = 0; i < columnCorners.Length; i++)
            {
                var cornerScreen = RectTransformUtility.WorldToScreenPoint(camera, columnCorners[i]);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, cornerScreen, camera, out var corner);
                min = Vector2.Min(min, corner);
                max = Vector2.Max(max, corner);
            }
            tapRect.anchoredPosition = (min + max) * .5f;
            tapRect.sizeDelta = max - min;
        }
        else
        {
            tapRect.anchoredPosition = point;
            tapRect.sizeDelta = flowerTapSize;
        }
        hand.rectTransform.anchoredPosition = point + new Vector2(68, -75);
        frameTime += Time.unscaledDeltaTime;
        if (handFrames != null && handFrames.Length > 0) hand.sprite = handFrames[(int)(frameTime * 10f) % handFrames.Length];
        hand.rectTransform.localScale = Vector3.one * (1f + .06f * Mathf.Sin(frameTime * 6f));
    }
    private void OnTap()
    {
        var movement = FlowerClickMoveController.Instance;
        if (!IsActive || waiting || movement == null || movement.IsAnimating) return;
        if (!choosingTarget)
        {
            var flower = branches[sourceColumns[step]].GetTopFlower();
            if (flower == null) return;
            // Gerçek oyun seçimini çalıştırırız; tutorial çiçekleri kendi başına taşımaz.
            movement.OnFlowerClicked(flower);
            choosingTarget = true; SetPrompt();
        }
        else
        {
            var source = branches[sourceColumns[step]];
            var target = branches[targetColumns[step]];
            // Hamle öncesindeki sayılar, geçerli taşıma ve tamamlanan dörtlüyü ayırt eder.
            int sourceCount = source.FlowerCount;
            int potsBeforeMove = collectedPots;
            movement.OnColumnClicked(target);
            // Taşıma reddedildiyse adımı ilerletmeden aynı hedefi göstermeye devam ederiz.
            if (source.FlowerCount == sourceCount) { SetPrompt(); return; }
            bool fillsPot = target.FlowerCount + sourceCount - source.FlowerCount == target.Capacity;
            waiting = true; tapTarget.interactable = false; hand.gameObject.SetActive(false);
            instruction.text = fillsPot ? "Four matching flowers fly into the pot!" : "Use an empty branch to make space";
            StartCoroutine(AfterMove(fillsPot, potsBeforeMove));
        }
    }
    private IEnumerator AfterMove(bool fillsPot, int potsBeforeMove)
    {
        yield return null;
        yield return new WaitUntil(() => FlowerClickMoveController.Instance == null || !FlowerClickMoveController.Instance.IsAnimating);
        // Dal taşıma kilidi erken kalkabilir; saksıya uçuşun bitişini ayrıca bekleriz.
        if (fillsPot)
            yield return new WaitUntil(() => !IsActive || collectedPots > potsBeforeMove);
        if (!IsActive) yield break;
        step++; choosingTarget = false; waiting = false;
        if (step < sourceColumns.Length) { SetPrompt(); yield break; }
        // İlk üç dalın indekslerini kontrol etmek yerine bütün saksıların dolduğunu doğrularız.
        if (collectedPots != tutorialLevel.potColors.Length) yield break;
        instruction.text = "Great job! Let's play!";
        yield return new WaitForSecondsRealtime(1.2f);
        GameData.CompleteTutorial();
        // Öğretici kaydından sonra mevcut kampanya leveline normal yükleme akışıyla döneriz.
        Cancel(); flow.FinishTutorial();
    }
}
