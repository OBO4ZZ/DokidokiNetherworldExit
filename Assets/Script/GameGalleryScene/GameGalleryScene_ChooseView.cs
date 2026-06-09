using UnityEngine;

public class GameGalleryScene_ChooseView : MonoBehaviour
{
    [SerializeField] private DifficultyManager difficultyManager;

    [HideInInspector] public Scene.SceneType SceneType;

    public void Easy()
    {
        SetDifficulty(DifficultyManager.Difficulty.Easy);
        ProcessScene();
    }

    public void Normal()
    {
        SetDifficulty(DifficultyManager.Difficulty.Normal);
        ProcessScene();
    }

    public void Hard()
    {
        SetDifficulty(DifficultyManager.Difficulty.Hard);
        ProcessScene();
    }

    private void ProcessScene()
    {
        Scene.Controller.LoadScene(Scene.TutorialScene);
        Scene.Controller.AddSceneBuffer(Scene.GetSceneNameByType(SceneType));
    }

    private void SetDifficulty(DifficultyManager.Difficulty type)
    {
        switch(SceneType)
        {
            case Scene.SceneType.Stage1:
                difficultyManager.Stage1 = type;
                break;
            case Scene.SceneType.Stage2:
                difficultyManager.Stage2 = type;
                break;
            case Scene.SceneType.Stage3:
                difficultyManager.Stage3 = type;
                break;
            case Scene.SceneType.Stage4:
                difficultyManager.Stage4 = type;
                break;
            case Scene.SceneType.Stage5:
                difficultyManager.Stage5 = type;
                break;
            case Scene.SceneType.Stage6:
                difficultyManager.Stage6 = type;
                break;
            case Scene.SceneType.Stage7:
                difficultyManager.Stage7 = type;
                break;
        }
    }

    public void Close()
    {
        Destroy(gameObject);
    }
}
