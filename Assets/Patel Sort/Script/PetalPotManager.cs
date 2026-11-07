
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
        PetalPotList.Clear();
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
        for (int i = 0; i < showPotCount; i++)
            ShowNextPot(PetalPotList[i].PotPositionState);
    }
    public void ShowNextPot(PotPositionState state)
    {
        if (PotList.Count < showPotCount)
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
            if (pot.FlowerColorId == colorId)
            {
                return pot;
            }
        }
        return PotList[0];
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
            completedPotState = pot.PotPositionState;
            PotList.Remove(pot);
            await Task.Delay(1500);
            ShowNextPot(completedPotState);
            OnPotCompleted?.Invoke();
        }
    }

}
