using System.Net;
using UnityEngine;
using UnityEngine.UI;
using SceneType = Scene.SceneType;

public class GameGalleryScene_Manager : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] ProgressData progressData;

    [Header("MonoBehavior")]
    [SerializeField] private GameObject sceneControllerPrefab;

    [Header("Buttons")]
    [SerializeField] private GameGalleryScene_Button stage1;
    [SerializeField] private GameGalleryScene_Button stage2;
    [SerializeField] private GameGalleryScene_Button stage3;
    [SerializeField] private GameGalleryScene_Button stage4;
    [SerializeField] private GameGalleryScene_Button stage5;
    [SerializeField] private GameGalleryScene_Button stage6;
    [SerializeField] private GameGalleryScene_Button stage7;

    private void Awake()
    {
        if (Scene.Controller == null) Instantiate(sceneControllerPrefab);

        stage1.IsUnlock = false;
        stage2.IsUnlock = false;
        stage3.IsUnlock = false;
        stage4.IsUnlock = false;
        stage5.IsUnlock = false;
        stage6.IsUnlock = false;
        stage7.IsUnlock = false;

        // I know this is Fucking awful code but I don't wanna thinking about the better code :(

        switch (progressData.MaxClearedScene)
        {
            case SceneType.Ending:
                goto case SceneType.Stage7;
            case SceneType.Stage7:
                stage7.IsUnlock = true;
                goto case SceneType.Stage6;
            case SceneType.Stage6:
                stage6.IsUnlock = true;
                goto case SceneType.Stage5;
            case SceneType.Stage5:
                stage5.IsUnlock = true;
                goto case SceneType.Stage4;
            case SceneType.Stage4:
                stage4.IsUnlock = true;
                goto case SceneType.Stage3;
            case SceneType.Stage3:
                stage3.IsUnlock = true;
                goto case SceneType.Stage2;
            case SceneType.Stage2:
                stage2.IsUnlock = true;
                goto case SceneType.Stage1;
            case SceneType.Stage1:
                stage1.IsUnlock = true;
                break;
            default:
                break;
        }
    }

    public void Close()
    {
		if (Scene.Controller != null)
		{
		Scene.Controller.LoadScene(Scene.Main);
		}
		else
		{
			Debug.LogWarning("오브젝트가비었어여");
		}
		//Scene.Controller.LoadScene(Scene.Gallery);
	}
}
