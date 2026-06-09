using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;

public class ArtGalleryScene_ArtView : MonoBehaviour
{
    [Header("Image")]
    [SerializeField] private Image artImage;


    [Header("Buttons")]
    public Button rightMoveButton;
    public Button leftMoveButton;

    [SerializeField] private GameObject downloadText;
    [SerializeField] private GameObject noDownloadText;

	public Image ArtImage => artImage;

    private ArtGalleryScene_SlotView slotView;

    public void Initialize(ArtGalleryScene_SlotView slotView, bool isLeftMoveExist, bool isRightMoveExist)
    {
        this.slotView = slotView;

        if (!isLeftMoveExist)
            Destroy(leftMoveButton.gameObject);
        if (!isRightMoveExist)
            Destroy(rightMoveButton.gameObject);
    }

    public void MoveRight()
    {
        slotView.MoveRight();
        
        Destroy();
        ArtGalleryScene_ScrollView.IsAllowScroll = false;
    }

    public void MoveLeft()
    {
        slotView.MoveLeft();
        
        Destroy();
        ArtGalleryScene_ScrollView.IsAllowScroll = false;
    }

    public void Destroy()
    {
        Destroy(gameObject);
        ArtGalleryScene_ScrollView.IsAllowScroll = true;
    }

    public void Download()
    {
        if(SystemInfo.operatingSystemFamily == OperatingSystemFamily.Windows)
        {
			Texture2D texture = artImage.sprite.texture;
			byte[] bytes = texture.EncodeToPNG();

			string downloadPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile) + "/Downloads";
			string fliePath = Path.Combine(downloadPath, artImage.sprite.name + ".png");

			File.WriteAllBytes(fliePath, bytes);
			downloadText.SetActive(true);
			StartCoroutine(DownloadText(true));
		}
        else 
        {
			noDownloadText.SetActive(true);
			StartCoroutine(DownloadText(false));
		}


    }
    private IEnumerator DownloadText(bool o)
    {
        yield return new WaitForSeconds(2);
        if(o)downloadText.SetActive(false);
        else noDownloadText.SetActive(false);
    }
}
