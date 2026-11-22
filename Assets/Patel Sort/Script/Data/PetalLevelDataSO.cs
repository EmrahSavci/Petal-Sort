using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Petal Sort/Level Data")]
public class PetalLevelDataSO : ScriptableObject
{
    public int LevelNumber;
    
    public int ColumnCount = 5;

    public FlowerColorId[] potColors;
    public Branch FlowerColumn;
    public List<PetalLevelData> LevelData;
}
[System.Serializable]
public class PetalLevelData
{
   
    public bool isEmptyColumn;
    public BranchBrushData BrushData;
   
    public FlowerColorId hiddenFlowerTargetColor;
    [Tooltip("Per-slot hidden colors, bottom to top. Empty/missing entries use hiddenFlowerTargetColor for older levels.")]
    public List<FlowerColorId> hiddenFlowerColorsBottomToTop = new List<FlowerColorId>();

    
   

    

    public FlowerColorId GetHiddenFlowerColor(int slot)
    {
        if (hiddenFlowerColorsBottomToTop != null && slot >= 0 && slot < hiddenFlowerColorsBottomToTop.Count)
        {
            var color = hiddenFlowerColorsBottomToTop[slot];
            if (color >= FlowerColorId.Blue && color <= FlowerColorId.lavante) return color;
        }
        return hiddenFlowerTargetColor;
    }
    [Tooltip("Soldan sağa doğru sıralı renkler")]
    public List<FlowerColorId> flowersLeftToRight = new List<FlowerColorId>();
}
[System.Serializable]
public class BranchBrushData
{
    public bool isHaveBrush;//Dalın açılması için gerekli olan çiçek renkleri var mı?
    public bool isSecretFlower;
    public bool isAddBranchPanel;
    public FlowerColorId brushOpenColors;//Dalın açılması için gerekli olan çiçek renkleri
    public int flowerCollectionCount;//Dalın açılması için toplanması gereken çiçek sayısı
    public Sprite collectFlowerSprite;//Dalın açılması için toplanması gereken çiçeklerin sprite'ı
    public Sprite collectSecretFlowerSprite;
}