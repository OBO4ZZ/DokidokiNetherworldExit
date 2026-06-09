using UnityEngine;

public class ArtGalleryScene_CloseButton : MonoBehaviour
{
    [Header("Scene Controller")]
    [SerializeField] private GameObject sceneControllerPrefab;
    
    public void Close()
    {
        Scene.Controller.LoadScene(Scene.Main);
		/*if(Scene.Controller == null) Instantiate(sceneControllerPrefab);

        Scene.Controller.LoadScene(Scene.Gallery);*/
	}
}
