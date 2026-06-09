using UnityEngine;

public class DifficultyController : MonoBehaviour
{
    [SerializeField] private DifficultyManager difficultyManager;

    /*
    public void Easy()
    {
        Debug.Log("Easy Called");
        SetDifficulty(DifficultyManager.Difficulty.Easy);
    }

    public void Normal()
    {
        SetDifficulty(DifficultyManager.Difficulty.Normal);
    }

    public void Hard()
    {
        SetDifficulty(DifficultyManager.Difficulty.Hard);
    }

    public void Play()
    {
        Scene.Controller.ProcessSceneBuffer();
    }
    */


    public void SetDifficulty(DifficultyManager.Difficulty difficulty)
    {
        string currentScene = Scene.Controller.SceneBuffer.Peek();

        if (currentScene == Scene.Stage1) difficultyManager.Stage1 = difficulty;
        else if (currentScene == Scene.Stage2) difficultyManager.Stage2 = difficulty;
        else if (currentScene == Scene.Stage3) difficultyManager.Stage3 = difficulty;
        else if (currentScene == Scene.Stage4) difficultyManager.Stage4 = difficulty;
        else if (currentScene == Scene.Stage5) difficultyManager.Stage5 = difficulty;
        else if (currentScene == Scene.Stage6) difficultyManager.Stage6 = difficulty;
        else if (currentScene == Scene.Stage7) difficultyManager.Stage7 = difficulty;
        else Debug.LogWarning("Warning : this scene don't need difficulty setting");
    }
}
