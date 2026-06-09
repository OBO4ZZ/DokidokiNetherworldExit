using UnityEngine;

public class MainScene_ButtonManager : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private GameObject startMenuPrefab;
    [SerializeField] private GameObject galleryMenuPrefab;

	private GameObject currentStartMenu;

    public void OpenStartMenu()
    {
        if (currentStartMenu == null) currentStartMenu = Instantiate(startMenuPrefab, canvas.transform);
        
        Scene.Controller.playType = SceneController.PlayType.Default;
    }

    public void MoveGalleryScene()
    {
		Instantiate(galleryMenuPrefab, canvas.transform);

		Scene.Controller.playType = SceneController.PlayType.Gallery;
    }

    public void MoveArtGalleryScene()
    {
        Scene.Controller.LoadScene(Scene.ArtGallery);

        Scene.Controller.playType = SceneController.PlayType.Gallery;
    }

    public void MoveGameGalleryScene()
    {
        Scene.Controller.LoadScene(Scene.GameGallery);

        Scene.Controller.playType = SceneController.PlayType.Gallery;
    }
}
