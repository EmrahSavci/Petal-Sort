using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PetalLevelLoader : MonoBehaviour
{
    public static PetalLevelLoader Instance { get; private set; }
    [Header("Oynatılacak Level")]
    [SerializeField] private bool isTestLevel;
    [SerializeField] private int testLevelIndex = 0;
    // YENI - Ayri freeze test asset'i; kampanyanin 250 level listesini degistirmez.
    [SerializeField] private PetalLevelDataSO testLevelData;
    [SerializeField] private PetalLevelDataSO currentLevelData;
    [Space(10)]
    [Header("Prefabs")]
    [SerializeField] private Branch[] branchPrefab;
    

    [Header("Sahnedeki hazır columnlar")]
    public List<Branch> sceneColumns = new List<Branch>();
    [SerializeField] private Transform[] columnsParent;
    
    [SerializeField] private PetalPotManager petalPotManager;
    [Header("Prefab ve Sprite")]
    [SerializeField] private PetalFlower flowerPrefab;
    [SerializeField] private FlowerDataSO[] flowerSpriteDatabase;

    [Header("UI")]
    [SerializeField] private TMPro.TextMeshProUGUI levelText;
    [SerializeField] private TMPro.TextMeshProUGUI movesText;
    [SerializeField] private BoosterCutColumn cutBooster;
    
    [SerializeField] private NewBoosterPanel newBoosterPanel;
    [SerializeField] private PetalLevelDataSO[] levels;
    [SerializeField] private bool loadOnStart = true;
    public int CurrentLevelIndex { get; private set; }
    public  Action LevelCompleted;
    public event Action LevelFailed;
    private readonly HashSet<Branch> finishedColumns = new HashSet<Branch>();
    private bool completionSent;
    private PetalBranchLayout branchLayout;
    // Tutorial raporlarını kampanya levellarından ayrı tutar.
    private bool analyticsTutorial;
    // Öğretici açıkken booster tanıtımlarının parmak yönlendirmesini örtmesini engelleriz.
    // Kampanya öğreticisinde booster tanıtımı kapalı kalır; analitik yine gerçek leveli raporlar.
    public bool IsGuidedLevel { get; set; }
    public bool IsTutorial => analyticsTutorial || IsGuidedLevel;
    public System.Collections.Generic.IReadOnlyList<Branch> ActiveColumns => sceneColumns;
    public void LoadTutorial(PetalLevelDataSO data) { analyticsTutorial = true; CurrentLevelIndex = 0; currentLevelData = data; LoadCurrentLevel(); if (levelText != null) levelText.text = "Tutorial"; }
    public bool HasLevel(int index) => levels != null && index > 0 && index <= levels.Length && levels[index - 1] != null;
    public bool LoadLevel(int index)
    {
        if (!HasLevel(index)) return false;
        analyticsTutorial = false;
        if (isTestLevel)
        {
            // YENI - Ozel test leveli kayitli level numarasini degistirmeden yuklenir.
            if (testLevelData != null)
            {
                CurrentLevelIndex = 0;
                currentLevelData = testLevelData;
                LoadCurrentLevel();
                return true;
            }
            GameData.SetLevel(testLevelIndex);
            CurrentLevelIndex = testLevelIndex;
            currentLevelData = levels[testLevelIndex - 1];
        }
        else
        {
            CurrentLevelIndex = index;
            currentLevelData = levels[index - 1];
        }

        LoadCurrentLevel();
        return true;
    }
    public void NotifyColumnCompleted(Branch column)
    {
        if (completionSent || column == null || column.isEmptyColumn || !column.IsCompleted || !sceneColumns.Contains(column)) return;
        finishedColumns.Add(column);
        int targets = 0;
        foreach (var c in sceneColumns)
        {
            if (c == null || c.isEmptyColumn) continue;
            targets++;
            if (!c.IsCompleted || !finishedColumns.Contains(c)) return;
        }
        if (targets == 0) return;
        CompleteLevel();
    }
    public void CompleteLevel()
    {
        // Dal ve saksı kontrolleri aynı sonucu bildirirse event ve ödül akışı yalnızca bir kez çalışır.
        if (completionSent) return;
        completionSent = true;
        // Ödül/reklam akışından önce bu denemenin başarılı sonucunu raporla.
        LevelProgressionAnalytics.Complete();
        LevelCompleted?.Invoke();
    }
    public int currentMoves;

    public Action<int> OnMove;



    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        // Aynı düzenleyici iki tarafın aralık ve güvenli büyüme sınırını birlikte yönetir.
        branchLayout = gameObject.AddComponent<PetalBranchLayout>();
        branchLayout.Initialize(columnsParent);
    }
    private void Start()
    {
        if (loadOnStart) LoadCurrentLevel();
    }

    public void LoadCurrentLevel()
    {
        IsGuidedLevel = false;
        if (currentLevelData == null)
        {
            Debug.LogError("Current Level Data atanmamış.");
            return;
        }

        if (flowerPrefab == null)
        {
            Debug.LogError("Flower Prefab atanmamış.");
            return;
        }

        if (FlowerClickMoveController.Instance != null) FlowerClickMoveController.Instance.ResetForLevel();
        ClearAllColumns();
        finishedColumns.Clear();
        completionSent = false;


       
        if (levelText != null)
            levelText.text = $"Level {(CurrentLevelIndex > 0 ? CurrentLevelIndex : currentLevelData.LevelNumber)}";

        if (movesText != null)
        {
            movesText.text = currentMoves.ToString();
            LeanTween.cancel(movesText.gameObject);
            movesText.transform.localScale = Vector3.one;
        }

        ColumnParentComponentActive(true);
        for (int i = 0; i < currentLevelData.ColumnCount; i++)
        {
            //if (i >= currentLevelData.columns.Count)
            //{
            //    sceneColumns[i].gameObject.SetActive(false);
            //    continue;
            //}

            PetalLevelData columnData = currentLevelData.LevelData[i];

            Branch column = Instantiate(branchPrefab[i % 2], columnsParent[i % 2]);
            // sceneColumns[i].gameObject.SetActive(true);
            sceneColumns.Add(column);
            column.name = "Column_" + (i + 1).ToString();
            column.LoadColumnData(
                columnData,
                currentLevelData.LevelData[i].hiddenFlowerTargetColor,
                flowerPrefab,
                flowerSpriteDatabase[GameData.GetFlowerSelected()]

            );
        }

       
        branchLayout.ResetForLevel();
        Debug.Log($"Level yüklendi: {(CurrentLevelIndex > 0 ? CurrentLevelIndex : currentLevelData.LevelNumber)}");
       petalPotManager.InitializePotManager(currentLevelData);
        FlowerClickMoveController.Instance.backMoveButton.Clickable(false);
        // Başarılı yükleme sonunda, gerçekten oynanan level numarasıyla Start gönder.
        LevelProgressionAnalytics.Begin(CurrentLevelIndex > 0 ? CurrentLevelIndex : currentLevelData.LevelNumber, analyticsTutorial);
       // ColumnParentComponentActive(false);
    }
    void ColumnParentComponentActive(bool enabled)
    {
        for (int i = 0; i < columnsParent.Length; i++)
        {
            columnsParent[i].GetComponent<VerticalLayoutGroup>().enabled = enabled;
        }
    }
    // Reklam ve booster dalları dahil iki alanda toplam en fazla 22 dal bulunabilir.
    public const int MaxColumnCount = 22;
    public bool CanAddExtraColumn => currentLevelData != null && sceneColumns.Count < MaxColumnCount;

    public void AddExtraColumn()
    {
        if (!CanAddExtraColumn) return;
        // Yeni dalı daha az dal bulunan tarafa ekleyerek alan başına 11 sınırını koruruz.
        int leftCount = 0, rightCount = 0;
        foreach (var existing in sceneColumns)
        {
            if (existing == null) continue;
            if (existing.transform.parent == columnsParent[0]) leftCount++;
            else if (existing.transform.parent == columnsParent[1]) rightCount++;
        }
        int side = leftCount <= rightCount ? 0 : 1;
        if ((side == 0 ? leftCount : rightCount) >= 11) return;
        Branch column = Instantiate(currentLevelData.FlowerColumn, columnsParent[side]);
        // sceneColumns[i].gameObject.SetActive(true);
        sceneColumns.Add(column);
        PetalLevelData extraColumn = new PetalLevelData();
        extraColumn.isEmptyColumn = true;
        extraColumn.BrushData = new BranchBrushData();
        column.LoadColumnData(
            extraColumn,
            extraColumn.hiddenFlowerTargetColor,
            flowerPrefab,
            flowerSpriteDatabase[GameData.GetFlowerSelected()]


        );
        branchLayout.Refresh();
    }
    private void ClearAllColumns()
    {
        for (int i = 0; i < columnsParent.Length; i++)
        {
            foreach (var column in columnsParent[i].GetComponentsInChildren<Branch>(true))
            {
                column.gameObject.SetActive(false);
                if (Application.isPlaying) Destroy(column.gameObject);
                else DestroyImmediate(column.gameObject);
            }

        }
        sceneColumns.Clear();
        petalPotManager.PetalPotList.Clear();
    }

    public void SetLevel(PetalLevelDataSO levelData)
    {
        analyticsTutorial = false;
        currentLevelData = levelData;
        LoadCurrentLevel();
    }
    public void ControllEmptyColumn()
    {
        FlowerClickMoveController.Instance.isHaveEmptyColumn = false;
        foreach (var column in sceneColumns)
        {
            // Reklam ve brush kilidi açılmadan bu dalları kullanılabilir boş alan saymayız.
            if (column == null || column.IsAddBranchPanel || column.IsHaveBrush) continue;
            if (!column.IsCompleted && column.targetColor == FlowerColorId.Empty)
            {
                FlowerClickMoveController.Instance.isHaveEmptyColumn = true;
            }
        }
        cutBooster.ActiveCutBooster();
    }
    public async void DecreaseMove(int moveCount)
    {
        currentMoves -= moveCount;


      

        if (currentMoves < 6)
        {
            LeanTween.scale(movesText.gameObject, Vector3.one * 1.2f, 0.2f).setLoopPingPong().setEaseInOutSine();
        }
        if (currentMoves < 0)
        {
            Debug.Log("Hamle bitti.");
            currentMoves = 0;
            // Bekleme sırasında yeni level açılırsa Fail eski denemeye ait kalır.
            int analyticsAttempt = LevelProgressionAnalytics.AttemptToken;
            await UniTask.Delay(2000);
            LevelFailed?.Invoke();
            LevelProgressionAnalytics.Fail(analyticsAttempt);

        }
        if (movesText != null)
            movesText.text = currentMoves.ToString();
    }
    public void AddMoved(int moveCount)
    {
        currentMoves += moveCount;
        if (movesText != null)
            movesText.text = currentMoves.ToString();
      
        if (currentMoves >= 6)
        {
            LeanTween.cancel(movesText.gameObject);
            movesText.transform.localScale = Vector3.one;
        }
    }
    public void ShowNewBooster(Sprite image, string name)
    {
        if (newBoosterPanel != null)
        {
            newBoosterPanel.SetBoosterData(image, name);
            newBoosterPanel.gameObject.SetActive(true);
        }
    }
}
