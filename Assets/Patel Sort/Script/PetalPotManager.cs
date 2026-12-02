
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public enum PotPositionState
{
    Left,
    Center,
    Right
}
public class PetalPotManager : MonoBehaviour
{
    public static PetalPotManager Instance { get; private set; }

    public PetalPot petalPotPrefab;
    public List<PetalPot> PetalPotList = new List<PetalPot>();
    public PetalPotDataSO potDataSO;
    public int totalPotCount => PetalPotList.Count;
    public int currentPotIndex = 0;
    public int showPotCount = 2;

    public PetalLevelDataSO levelDataSO;
    public List<PetalPot> PotList;

    public Action OnPotCompleted;

    public PotPositionState completedPotState;
    // Eski levelin bekleyen saksı işlemleri yeni leveli değiştirmemelidir.
    private int levelVersion;
    private bool completionSent;
    private void OnEnable()
    {
       
    }
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    public void InitializePotManager(PetalLevelDataSO levelData)
    {
        levelDataSO = levelData;
        // Yeni yükleme önceki gecikmeli işlemleri geçersiz kılar ve eski saksıları temizler.
        levelVersion++;
        completionSent = false;
        foreach (var oldPot in GetComponentsInChildren<PetalPot>(true))
        {
            oldPot.gameObject.SetActive(false);
            Destroy(oldPot.gameObject);
        }
        PetalPotList.Clear();
        // Aktif saksı listesi de temizlenir; tutorialdan kampanyaya eski referans taşınmaz.
        PotList.Clear();
        currentPotIndex = 0;
        int spawnPos = 0;
        foreach (var colorId in levelData.potColors)
        {

            PetalPot petal = Instantiate(petalPotPrefab, transform);
           // petal.transform.localPosition = spawnPos % 2 == 0 ? new Vector3(-120, 0, 0) : new Vector3(120, 0, 0);
           petal.PotPositionState = spawnPos % 2 == 0 ? PotPositionState.Left : PotPositionState.Right;
            petal.SetPotData(colorId);
            PetalPotList.Add(petal);
            spawnPos++;
        }
        // Saksı sayısı iki adetten az olan verilerde de dizi sınırları korunur.
        for (int i = 0; i < Mathf.Min(showPotCount, PetalPotList.Count); i++)
            ShowNextPot(PetalPotList[i].PotPositionState);
    }
    public void ShowNextPot(PotPositionState state)
    {
        // Kuyruk bittiyse mevcut saksıları korur, listenin dışına erişmeyiz.
        if (PotList.Count < showPotCount && currentPotIndex < PetalPotList.Count)
        {
            ShowCurrentPot(PetalPotList[currentPotIndex].FlowerColorId, state);
            PotList.Add(PetalPotList[currentPotIndex]);
            currentPotIndex++;

        }
    }
    public PetalPot GetCompletedPot(FlowerColorId colorId)
    {
        foreach (var pot in PotList)
        {
            if (pot != null && pot.FlowerColorId == colorId && pot.CanCollect)
            {
                return pot;
            }
        }
        // Uygun saksı yokken başka renkteki veya çıkmakta olan saksıyı hedef yapmayız.
        return null;
    }
    int showPetalPotCount = 0;
    public void ShowCurrentPot(FlowerColorId colorId, PotPositionState state)
    {


        PetalPotList[currentPotIndex].ShowPot(state);
        showPetalPotCount++;
        if (showPetalPotCount >= showPotCount)
            showPetalPotCount = 0;





    }
    public async void RemoveCompletedPot(PetalPot pot)
    {
        if (PotList.Contains(pot))
        {
            // Pozisyon ve level sürümü bu işlem için saklanır; eşzamanlı tamamlanmalar karışmaz.
            int version = levelVersion;
            PotPositionState state = pot.PotPositionState;
            completedPotState = pot.PotPositionState;
            PotList.Remove(pot);
            await Task.Delay(500);
            // Bu sırada level değişmiş veya yönetici silinmişse eski işlemi sonlandırırız.
            if (this == null || version != levelVersion) return;
            ShowNextPot(state);
            // Tutorial bir sonraki dokunuşu ancak yeni saksı yerini aldıktan sonra gösterir.
            OnPotCompleted?.Invoke();
            // İlk saksıda değil, kuyruk ve aktif saksılar tamamen bittiğinde level tamamlanır.
            if (!completionSent && currentPotIndex == PetalPotList.Count && PotList.Count == 0)
            {
                completionSent = true;
                // Son saksıda Start ile eşleşen Complete eventini, sonuç ekranından önce göndeririz.
                PetalLevelLoader.Instance.CompleteLevel();
            }
        }
    }

}
