
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="FlowerData",menuName ="Petal Sort/Flower Data")]
public class FlowerDataSO : ScriptableObject
{
    public FlowerType FlowerType;
    public List<FlowerData> flowerDatas = new List<FlowerData>();

    public FlowerData GetData(FlowerColorId colorId)

    {
        foreach (FlowerData data in flowerDatas)
        {
            if(colorId==data.ColorId)
                return data;
        }

        Debug.LogWarning($"Data bulunamadı: {colorId}");
        return null;
    }
}
[System.Serializable]
public class FlowerData
{
    public FlowerColorId ColorId;
    public Sprite SleepSprite;
    public Sprite IdleSprite;
    public Sprite SelectSprite;

    public Color ParticleColor;
}