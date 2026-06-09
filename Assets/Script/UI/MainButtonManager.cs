using UnityEngine;
using UnityEngine.SceneManagement;

public class MainButtonManager : MonoBehaviour
{
	public Canvas canvas;

	[SerializeField] private GameObject optionPrefab;
	[SerializeField] private GameObject exitPrefab;

	private GameObject exit;
	public void Gallery()
	{
		//SceneManager.LoadScene("GalleryScene");
	}
	
	public void Exit()
	{
		print("³ª°¨");
		Application.Quit();
	}
	public void ExitOpen()
	{
		exit = Instantiate(exitPrefab, canvas.transform);
	}
	public void ExitClose()
	{
		Destroy(this.gameObject);
	}
	public void OptionOpen()
	{
		GameObject option = Instantiate(optionPrefab, canvas.transform);
	}
}
