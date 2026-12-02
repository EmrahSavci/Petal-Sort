using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed partial class FirstGameTutorial : MonoBehaviour
{
    [SerializeField] private PetalLevelDataSO tutorialLevel;
    [SerializeField] private GameObject overlay;
    [SerializeField] private Button tapTarget;
    [SerializeField] private Image hand;
    [SerializeField] private Sprite[] handFrames;
    [SerializeField] private TextMeshProUGUI instruction;
    [SerializeField] private int[] sourceColumns = { 0, 2, 1, 3 };
    [SerializeField] private int[] targetColumns = { 3, 0, 2, 1 };
    [Serializable] private sealed class CampaignGuide
    {
        public int levelNumber;
        public int[] sourceColumns;
        public int[] targetColumns;
    }
    [SerializeField] private CampaignGuide[] campaignGuides;
    [SerializeField, Min(3f)] private float idleHintDelay = 8f;
    private PetalLevelLoader loader;
    private LevelFlow flow;
    private PetalPotManager potManager;
    private FlowerClickMoveController movement;
    private Canvas canvas;
    private RectTransform tapRect, focusRect;
    private Image blocker;
    private Transform focus;
    private Action tapAction;
    private Branch[] branches;
    private bool tapped, levelEnded, passiveHint;
    private int collectedPots;
    private float frameTime, lastInput;
    private readonly Vector3[] corners = new Vector3[4];
    public bool IsActive { get; private set; }
    public bool ShouldStart => tutorialLevel != null && !GameData.TutorialCompleted;

    [ContextMenu("Reset Tutorial Progress")]
    private void ResetTutorialProgress()
    {
        PlayerPrefs.DeleteKey(GameData.TutorialCompletedKey);
        for (int i = 1; i <= 3; i++) PlayerPrefs.DeleteKey(GameData.LevelTutorialKey(i));
        PlayerPrefs.DeleteKey(HiddenKey);
        PlayerPrefs.DeleteKey(BrushKey(false));
        PlayerPrefs.DeleteKey(BrushKey(true));
        foreach (var b in FindObjectsByType<BoosterBase>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            PlayerPrefs.DeleteKey(BoosterKey(b));
        // Hediye kaydını silmeyiz; öğreticiyi sıfırlamak tekrar tekrar hak vermez.
        PlayerPrefs.Save();
    }
    private void Awake()
    {
        canvas = overlay.GetComponentInParent<Canvas>();
        tapRect = tapTarget.GetComponent<RectTransform>();
        blocker = overlay.GetComponent<Image>();
        hand.raycastTarget = instruction.raycastTarget = false;
        instruction.enableAutoSizing = true;
        instruction.fontSizeMin = 34f;
        instruction.fontSizeMax = 56f;
        instruction.enableWordWrapping = true;
        tapTarget.onClick.AddListener(OnTap);
    }
    private void OnDestroy() { if (tapTarget != null) tapTarget.onClick.RemoveListener(OnTap); }
    private void OnDisable() => Cancel();
    public void Begin(PetalLevelLoader levelLoader, LevelFlow levelFlow)
    {
        Cancel();
        levelLoader.LoadTutorial(tutorialLevel);
        Attach(levelLoader, levelFlow);
        StartCoroutine(OpeningLesson(0, sourceColumns, targetColumns));
    }
    public bool TryBeginCampaign(PetalLevelLoader levelLoader, LevelFlow levelFlow)
    {
        Cancel();
        Attach(levelLoader, levelFlow);
        int level = loader.CurrentLevelIndex;
        if (level <= 0) return false;
        var guide = campaignGuides?.FirstOrDefault(g => g.levelNumber == level);
        if (level == 1 && !GameData.IsLevelTutorialCompleted(1) && guide != null
            && guide.sourceColumns != null && guide.targetColumns != null && guide.sourceColumns.Length > 0
            && guide.sourceColumns.Length == guide.targetColumns.Length
            && guide.sourceColumns.Concat(guide.targetColumns).All(i => i >= 0 && i < branches.Length))
            StartCoroutine(OpeningLesson(level, guide.sourceColumns, guide.targetColumns));
        // Diğer dersler bütün bölümü oynatmaz; uygun gerçek hamle ortaya çıktığında başlar.
        StartCoroutine(ContextLessons(level));
        return IsActive;
    }
    private void Attach(PetalLevelLoader levelLoader, LevelFlow levelFlow)
    {
        loader = levelLoader; flow = levelFlow;
        branches = loader.ActiveColumns.ToArray();
        movement = FlowerClickMoveController.Instance;
        potManager = PetalPotManager.Instance;
        collectedPots = 0; levelEnded = false; lastInput = Time.unscaledTime;
        potManager.OnPotCompleted += OnPotCollected;
        loader.LevelCompleted += OnLevelEnded;
        loader.LevelFailed += OnLevelEnded;
        movement.PlayerInteracted += OnPlayerInput;
    }
    public void Cancel()
    {
        StopAllCoroutines();
        if (demoBooster != null) RefundUnfinishedDemo();
        if (potManager != null) potManager.OnPotCompleted -= OnPotCollected;
        if (loader != null)
        {
            loader.LevelCompleted -= OnLevelEnded;
            loader.LevelFailed -= OnLevelEnded;
            loader.IsGuidedLevel = false;
        }
        if (movement != null) movement.PlayerInteracted -= OnPlayerInput;
        IsActive = passiveHint = false; focus = null; tapAction = null;
        potManager = null; branches = null;
        if (overlay != null) overlay.SetActive(false);
    }
    private void OnPotCollected() => collectedPots++;
    private void OnLevelEnded() { levelEnded = true; if (!IsActive) HidePrompt(); }
    private void OnPlayerInput()
    {
        lastInput = Time.unscaledTime;
        if (passiveHint) HidePrompt();
    }
    private IEnumerator OpeningLesson(int level, int[] sources, int[] targets)
    {
        // İlk eşleşmeden sonra kalan saksılar tamamen oyuncuya bırakılır.
        for (int i = 0; i < sources.Length && (level == 0 || collectedPots == 0); i++)
            yield return TeachMove(branches[sources[i]], branches[targets[i]]);
        yield return Message("Great! Collect the remaining flowers yourself.");
        if (level > 0) GameData.CompleteLevelTutorial(level);
        else GameData.CompleteTutorial();
        HidePrompt();
        if (level == 0) flow.FinishTutorial();
    }
    private IEnumerator TeachMove(Branch source, Branch target)
    {
        if (!Available(source) || !Available(target)) yield break;
        movement.DeselectFlowers();
        bool hidden = HasHiddenBelowGroup(source);
        yield return Point(source.GetTopFlower().transform,
            hidden ? "Move these flowers to reveal a hidden color" : "Tap the flowers at the branch tip",
            () => movement.OnFlowerClicked(source.GetTopFlower()));
        int before = source.FlowerCount, potsBefore = collectedPots;
        bool fillsPot = target.FlowerCount + target.GetAcceptableMoveCount(source.GetSelectedGroupFromTopFlower(source.GetTopFlower())) == target.Capacity
            && target.Flowers.All(f => f.colorId == source.GetTopFlowerColor())
            && potManager.GetCompletedPot(source.GetTopFlowerColor()) != null;
        yield return Point(target.FlowerContainer, target.FlowerCount == 0
            ? "Tap the empty branch to make space" : "Match these flowers on this branch",
            () => movement.OnColumnClicked(target), (RectTransform)target.transform);
        if (source.FlowerCount == before) { HidePrompt(); yield break; }
        Waiting(hidden ? "Watch the hidden color appear!" : fillsPot
            ? "Four matching flowers fly into the pot!" : "Use the free space to sort the flowers");
        yield return new WaitUntil(() => !movement.IsAnimating);
        if (fillsPot) yield return new WaitUntil(() => collectedPots > potsBefore || levelEnded);
        yield return new WaitForSecondsRealtime(.6f);
        HidePrompt();
    }
    private IEnumerator Point(Transform target, string text, Action action, RectTransform hitArea = null)
    {
        ShowPrompt(target, text, true, action, hitArea);
        yield return new WaitUntil(() => tapped);
    }
    private IEnumerator Message(string text)
    {
        if (levelEnded) yield break;
        Waiting(text);
        yield return new WaitForSecondsRealtime(1.8f);
        HidePrompt();
    }
    private void Waiting(string text) => ShowPrompt(null, text, true, null);
    private void ShowPrompt(Transform target, string text, bool blocks, Action action = null, RectTransform hitArea = null)
    {
        IsActive = blocks; passiveHint = !blocks;
        loader.IsGuidedLevel = blocks;
        focus = target; focusRect = hitArea;
        tapAction = action; tapped = false;
        instruction.text = text;
        if (blocker != null) blocker.raycastTarget = blocks;
        tapTarget.gameObject.SetActive(blocks && action != null);
        tapTarget.interactable = action != null;
        hand.gameObject.SetActive(target != null);
        overlay.transform.SetAsLastSibling();
        overlay.SetActive(true);
    }
    private void HidePrompt()
    {
        IsActive = passiveHint = false;
        focus = null; tapAction = null;
        if (loader != null) loader.IsGuidedLevel = false;
        overlay.SetActive(false);
        lastInput = Time.unscaledTime;
        // Son saksı ders sırasında dolduysa ertelenen sonuç panelini şimdi açarız.
        if (flow != null) flow.OnGuidanceFinished();
    }
    private void OnTap()
    {
        if (!IsActive || tapped || tapAction == null) return;
        tapped = true;
        tapTarget.interactable = false;
        tapAction.Invoke();
    }
    private void LateUpdate()
    {
        if ((!IsActive && !passiveHint) || focus == null) return;
        var rect = (RectTransform)overlay.transform;
        var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(camera, focus.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, camera, out var point);
        if (focusRect != null)
        {
            focusRect.GetWorldCorners(corners);
            Vector2 min = Vector2.positiveInfinity, max = Vector2.negativeInfinity;
            foreach (var corner in corners)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,
                    RectTransformUtility.WorldToScreenPoint(camera, corner), camera, out var local);
                min = Vector2.Min(min, local); max = Vector2.Max(max, local);
            }
            tapRect.anchoredPosition = (min + max) * .5f;
            tapRect.sizeDelta = max - min;
        }
        else { tapRect.anchoredPosition = point; tapRect.sizeDelta = new Vector2(140f, 140f); }
        frameTime += Time.unscaledDeltaTime;
        if (handFrames != null && handFrames.Length > 0) hand.sprite = handFrames[(int)(frameTime * 10f) % handFrames.Length];
        float facing = point.x > 0f ? -1f : 1f;
        float pulse = 1f + .06f * Mathf.Sin(frameTime * 6f);
        hand.rectTransform.localScale = new Vector3(facing * pulse, pulse, 1f);
        var halfSize = hand.rectTransform.rect.size * (pulse * .5f);
        var position = point + new Vector2(68f * facing, -75f);
        position.x = Mathf.Clamp(position.x, rect.rect.xMin + halfSize.x + 8f, rect.rect.xMax - halfSize.x - 8f);
        position.y = Mathf.Clamp(position.y, rect.rect.yMin + halfSize.y + 8f, rect.rect.yMax - halfSize.y - 8f);
        hand.rectTransform.anchoredPosition = position;
    }
    private static bool Available(Branch b) => b != null && !b.IsBusy && !b.IsCompleted && !b.IsHaveBrush && !b.IsAddBranchPanel;
    private static bool HasHiddenBelowGroup(Branch b)
    {
        var group = b.GetSelectedGroupFromTopFlower(b.GetTopFlower());
        int below = b.FlowerCount - (group?.Count ?? 0) - 1;
        return group != null && group.Count > 0 && below >= 0 && b.Flowers[below].colorId == FlowerColorId.Gray;
    }
}
