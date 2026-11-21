using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class FlowerCollection : MonoBehaviour
{

    [SerializeField] private List<FlowerCard> flowerCardList=new List<FlowerCard>();
    [SerializeField] private Button backButton;

    private void OnEnable()
    {
        SetFlowerInfo();
    }
    void SetFlowerInfo()
    {
        for(int i=0;i<flowerCardList.Count;i++)
        {
            flowerCardList[i].SetFlowerInfo(GameData.GetFlowerIndex(), i);
        }
    }
}
