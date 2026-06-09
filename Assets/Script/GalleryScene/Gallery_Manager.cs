using UnityEngine;

public class Gallery_Manager : MonoBehaviour
{
    [Header("Scene Controller")]
    [SerializeField] private GameObject sceneControllerPrefab;

    private void Awake()
    {
        if(Scene.Controller == null) Instantiate(sceneControllerPrefab);
    }

    public void MoveMainScene()
    {
        Scene.Controller.LoadScene(Scene.Main);
    }
	public void OnDestroy()
	{
        Destroy(gameObject);
	}

	public void MoveArtGalleryScene()
    {
        Scene.Controller.LoadScene(Scene.ArtGallery);
    }

    public void MoveGameGalleryScene()
    {
        Scene.Controller.LoadScene(Scene.GameGallery);
    }
}
