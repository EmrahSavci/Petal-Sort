
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Pot Data",menuName ="Petal Sort/Pot Data")]
public class PetalPotDataSO : ScriptableObject
{
    public List<PotData> potDatas = new List<PotData>();

    public Sprite GetPotSprite(FlowerColorId colorId)
    {
        foreach (var potData in potDatas)
        {
            if (colorId == potData.ColorId)
                return potData.PotSprite;
        }
        return null;
    }
}
[System.Serializable]
public class PotData
{
    public FlowerColorId ColorId;
    public Sprite PotSprite;
}