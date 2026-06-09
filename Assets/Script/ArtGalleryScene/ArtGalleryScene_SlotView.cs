using UnityEngine;
using UnityEngine.UI;

public class ArtGalleryScene_SlotView : MonoBehaviour
{
    [HideInInspector] public string Summary;

    [HideInInspector] public ArtGalleryScene_SlotView rightSlotView;
    [HideInInspector] public ArtGalleryScene_SlotView leftSlotView;

//======================================================================================== HideInInspector

    [SerializeField] private GameObject artViewPrefab;

    [SerializeField] private Sprite lockImage;

    private ArtGalleryData.ArtData ArtData;

    private Image slotViewImage;

    private void Awake()
    {
        slotViewImage = GetComponent<Image>();
    }

    public void Initialize(ArtGalleryData.ArtData data)
    {
        ArtData = data;

        if(ArtData.IsUnlocked) 
            slotViewImage.sprite = ArtData.sprite;
        else
            slotViewImage.sprite = lockImage;
    }

    public void ShowImage()
    {
        GameObject tempObject = Instantiate(artViewPrefab, ArtGalleryScene_Manager.Canvas.transform);

        bool isLeftSlotExist = leftSlotView != null;
        bool isRightSlotExist = rightSlotView != null;

        ArtGalleryScene_ArtView tempArtView = tempObject.GetComponent<ArtGalleryScene_ArtView>();

        tempArtView.Initialize(this, isLeftSlotExist, isRightSlotExist);
        tempArtView.ArtImage.sprite = slotViewImage.sprite;

        ArtGalleryScene_ScrollView.IsAllowScroll = false;
    }

    public void MoveRight() => rightSlotView.ShowImage();
    public void MoveLeft() => leftSlotView.ShowImage();
}
