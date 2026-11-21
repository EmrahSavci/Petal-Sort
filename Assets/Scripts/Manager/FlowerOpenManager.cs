
using System.Collections.Generic;
using UnityEngine;

public class FlowerOpenManager : MonoBehaviour
{
    public static FlowerOpenManager Instance { get; private set; }

    public List<Sprite> flowerOpenSprites;
    public List<Sprite> flowerSilhouetteSprites;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            
        }
       
    }
    public Sprite GetFlowerOpenSprite(int index)
    {
        if (index >= 0 && index < flowerOpenSprites.Count)
        {
            return flowerOpenSprites[index];
        }
        else
        {
            Debug.LogWarning("Invalid flower index: " + index);
            return null;
        }
    }
    public Sprite GetFlowerSilhouetteSprite(int index)
    {
        if (index >= 0 && index < flowerSilhouetteSprites.Count)
        {
            return flowerSilhouetteSprites[index];
        }
        else
        {
            Debug.LogWarning("Invalid flower index: " + index);
            return null;
        }
    }
}
