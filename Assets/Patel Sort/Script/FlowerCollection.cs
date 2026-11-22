using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class FlowerCollection : MonoBehaviour
{

    [SerializeField] private List<FlowerCard> flowerCardList = new List<FlowerCard>();
    [SerializeField] private Button backButton;

    public Action<int> OnFlowerSelected;
    private void OnEnable()
    {
        OnFlowerSelected += ChangeSelectedFlower;
        SetFlowerInfo();
    }
    void OnDisable()
    {
        OnFlowerSelected -= ChangeSelectedFlower;
    }
    void SetFlowerInfo()
    {
        for (int i = 0; i < flowerCardList.Count; i++)
        {
            flowerCardList[i].SetFlowerInfo(GameData.GetFlowerIndex(), i, OnFlowerSelected);
        }
    }
    void ChangeSelectedFlower(int flowerIndex)
    {
        GameData.SetFlowerSelected(flowerIndex);
        for (int i = 0; i < flowerCardList.Count; i++)
        {
            flowerCardList[i].SetSelectedFlower(flowerCardList[i].flowerIndex == flowerIndex);
        }
    }
}
