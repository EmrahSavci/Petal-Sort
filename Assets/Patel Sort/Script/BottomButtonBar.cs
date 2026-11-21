using System;
using UnityEngine;
using UnityEngine.UI;

public class BottomButtonBar : MonoBehaviour
{
    [SerializeField] private Button homeButton;
    [SerializeField] private Button CollectionButton;
    [SerializeField] private Button triporyButton;

    [SerializeField] private GameObject[] buttonImages;
    [SerializeField] private GameObject purpleBg;
    [SerializeField] private float[] purpleBgMovePos;
    [SerializeField] private GameObject[] panels;

    void Start()
    {
        homeButton.onClick.AddListener(() => OnButtonClick(0));
        CollectionButton.onClick.AddListener(() => OnButtonClick(1));
        triporyButton.onClick.AddListener(() => OnButtonClick(2));


    }
    void OnEnable()
    {
        OnButtonClick(0);
    }
    private void OnButtonClick(int v)
    {
        

        LeanTween.moveX(purpleBg.GetComponent<RectTransform>(), purpleBgMovePos[v], 0.3f).setEase(LeanTweenType.linear).setOnComplete(() => {
            foreach (var item in buttonImages)
            {
                item.SetActive(false);
            }
            buttonImages[v].SetActive(true);
        });

        for (int i = 0; i < panels.Length; i++)
        {
            if (i == v)
                panels[i].SetActive(true);
            else
                panels[i].SetActive(false);
        }
    }
}
