using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFlowManager : MonoBehaviour
{
    public Scene.SceneType MoveSceneType;

    [Header("Scriptable")]
    [SerializeField] private ProgressData progressData;
    [SerializeField] private ArtGalleryData artGalleryData;
    [SerializeField] private DifficultyManager difficultyManager;

    [Header("Prefab")]
    [SerializeField] private GameObject sceneControllerPrefab;
    [SerializeField] private GameObject defeatPrefab_default;
    [SerializeField] private GameObject defeatPrefab_gallery;
    [SerializeField] private GameObject victoryPrefab;

    [HideInInspector] public bool IsWin;
    private bool isEnd = false;

    private void Awake()
    {
        if(Scene.Controller == null) Instantiate(sceneControllerPrefab);
    }

    public void OnVictory()
    {
        if(!isEnd)
        {
            isEnd = true;
            IsWin = true;
            
            Instantiate(victoryPrefab).GetComponent<VictoryPrefabManager>().SceneFlowManager = this;
            
            switch(MoveSceneType)
            {
                case Scene.SceneType.Stage3:
                    if (difficultyManager.Stage2 == DifficultyManager.Difficulty.Hard) artGalleryData.Art34.IsUnlocked = true;
                    break;
                case Scene.SceneType.Stage4:
                    if (difficultyManager.Stage3 == DifficultyManager.Difficulty.Hard) artGalleryData.Art35.IsUnlocked = true;
                    break;
                case Scene.SceneType.Stage5:
                    if (difficultyManager.Stage4 == DifficultyManager.Difficulty.Hard) artGalleryData.Art36.IsUnlocked = true;
                    break;
                case Scene.SceneType.Stage6:
                    if (difficultyManager.Stage5 == DifficultyManager.Difficulty.Hard) artGalleryData.Art37.IsUnlocked = true;
                    break;
                case Scene.SceneType.Stage7:
                    if (difficultyManager.Stage6 == DifficultyManager.Difficulty.Hard) artGalleryData.Art38.IsUnlocked = true;
                    break;
                case Scene.SceneType.Ending:
                    if (difficultyManager.Stage7 == DifficultyManager.Difficulty.Hard) artGalleryData.Art39.IsUnlocked = true;
                    break;
                default:
                    break;
            }

            if(progressData.CurrentPlayType == ProgressData.PlayType.Default)
            {
                switch (MoveSceneType)
                {
                    case Scene.SceneType.Stage2:
                        artGalleryData.Art22.IsUnlocked = true;
                        break;
                    case Scene.SceneType.Stage3:
                        artGalleryData.Art23.IsUnlocked = true;
                        break;
                    case Scene.SceneType.Stage4:
                        artGalleryData.Art24.IsUnlocked = true;
                        break;
                    case Scene.SceneType.Stage5:
                        artGalleryData.Art25.IsUnlocked = true;
                        break;
                    case Scene.SceneType.Stage6:
                        artGalleryData.Art26.IsUnlocked = true;
                        break;
                    case Scene.SceneType.Stage7:
                        artGalleryData.Art27.IsUnlocked = true;
                        break;
                    case Scene.SceneType.Ending:
                        artGalleryData.Art28.IsUnlocked = true;
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (MoveSceneType)
                {
                    case Scene.SceneType.Stage2:
                        artGalleryData.Art42.IsUnlocked = true;
                        break;
                    case Scene.SceneType.Stage6:
                        artGalleryData.Art40.IsUnlocked = true;
                        break;
                    case Scene.SceneType.Stage7:
                        artGalleryData.Art43.IsUnlocked = true;
                        break;
                    default:
                        break;
                }
            }

            artGalleryData.SaveData();
        }
    }

    public void OnDefeat()
    {
        if (!isEnd)
        {
            isEnd = true;
            IsWin = false;

            if (Scene.Controller.playType == SceneController.PlayType.Gallery || progressData.CurrentPlayType == ProgressData.PlayType.Hard)
                Instantiate(defeatPrefab_gallery).GetComponent<DefeatPrefabManager>().SceneFlowManager = this;
            else
                Instantiate(defeatPrefab_default).GetComponent<DefeatPrefabManager>().SceneFlowManager = this;
            
        }
    }

    public void Move()
    {
        if(IsWin)
        {
            if (Scene.Controller.playType == SceneController.PlayType.Default)
            {
                progressData.SetMaxClearedScene(SceneManager.GetActiveScene().name);
                progressData.SetCurrentPlayingScene(Scene.GetSceneNameByType(MoveSceneType));

                Scene.Controller.AddSceneBuffer(Scene.GetSceneNameByType(MoveSceneType));
                Scene.Controller.LoadScene(Scene.Story);
            }
            else if (Scene.Controller.playType == SceneController.PlayType.Gallery)
            {
                Scene.Controller.LoadScene(Scene.GameGallery);
            }
            else Debug.LogError("Error : Wrong PlayType");
        }
        else
        {
            if (Scene.Controller.playType == SceneController.PlayType.Default)
            {
                switch(progressData.CurrentPlayType)
                {
                    case ProgressData.PlayType.Default:
                        Scene.Controller.ReloadScene();
                        break;
                    case ProgressData.PlayType.Hard:
                        Debug.Log("Initialize Progress");
                        progressData.CurrentPlayingScene = Scene.SceneType.Stage1;

                        Scene.Controller.AddSceneBuffer(Scene.Stage1);
                        Scene.Controller.LoadScene(Scene.Story);
                        break;
                }
                
            }
            else if (Scene.Controller.playType == SceneController.PlayType.Gallery)
            {
                Scene.Controller.LoadScene(Scene.GameGallery);
            }
            else Debug.LogError("Error : Wrong PlayType");
        }
    }
}

