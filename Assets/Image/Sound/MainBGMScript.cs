using UnityEngine;
using UnityEngine.SceneManagement;

public class MainBGMScript : MonoBehaviour
{
	[SerializeField]private SceneController sceneScript;
	private void Start()
	{
		if (sceneScript = null) print("null");
		DontDestroyOnLoad(this.gameObject);

		if (sceneScript.CurrentScene != Scene.Main
			&& sceneScript.CurrentScene != Scene.ArtGallery
			&& sceneScript.CurrentScene != Scene.GameGallery)
		{
			Destroy(this.gameObject);
		}
	}


}
