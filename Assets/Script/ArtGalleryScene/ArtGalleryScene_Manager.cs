using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class ArtGalleryScene_Manager : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] private ArtGalleryData artGalleryData;

    [Header("Canvas")]
    [SerializeField] private Canvas canvas;
    public static Canvas Canvas;

    [Header("Spawn Object")]
    [SerializeField] private GameObject slotViewSpawnObject;

    [Header("Prefabs")]
    [SerializeField] private GameObject artSlotPrefab;

    [Header("Position Setting")]
    [SerializeField] private int horizonAllocateNumber;
    [SerializeField] private Vector2 startPosition;
    [SerializeField] private float horizontalInterval;
    [SerializeField] private float verticalInterval;

    private void Awake()
    {
        Canvas = canvas;

        artGalleryData.Art41.IsUnlocked = true;
        artGalleryData.Art44.IsUnlocked = true;
        artGalleryData.SaveData();
        artGalleryData.LoadData();

        GenerateSlot();
    }

    private void GenerateSlot()
    {
        Vector2 toPos = startPosition;

        List<ArtGalleryScene_SlotView> currentSlotViews = new();

        for (int verticalIndex = 0; verticalIndex <= artGalleryData.Datas.Length / horizonAllocateNumber; verticalIndex++)
        {
            toPos.x = startPosition.x;
            
            for (int horizontalIndex = 0; horizontalIndex < Mathf.Min((artGalleryData.Datas.Length - verticalIndex * horizonAllocateNumber), horizonAllocateNumber); horizontalIndex++)
            {
                GameObject tempObject = Instantiate(artSlotPrefab, slotViewSpawnObject.transform);
                tempObject.GetComponent<RectTransform>().anchoredPosition = toPos;
                currentSlotViews.Add(tempObject.GetComponent<ArtGalleryScene_SlotView>());

                tempObject.GetComponent<ArtGalleryScene_SlotView>().Initialize(artGalleryData.Datas[verticalIndex * horizonAllocateNumber + horizontalIndex]);

                toPos.x += horizontalInterval;
            }
            toPos.y -= verticalInterval;
        }

        ConnectSlots(currentSlotViews);
    }

    private void ConnectSlots(List<ArtGalleryScene_SlotView> slotViews)
    {
        for (int index = 0; index < slotViews.Count; index++)
        {
            if (index - 1 < 0)
                slotViews[index].leftSlotView = null;
            else
                slotViews[index].leftSlotView = slotViews[index - 1];

            if (index + 1 >= slotViews.Count)
                slotViews[index].rightSlotView = null;
            else
                slotViews[index].rightSlotView = slotViews[index + 1];
        }
    }
}