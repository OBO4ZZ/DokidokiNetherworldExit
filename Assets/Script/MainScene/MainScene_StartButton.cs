using UnityEngine;

public class MainScene_StartButton : MonoBehaviour
{
    [Header("Scriptable")]
    public ProgressData progressData;
    [SerializeField] private TutorialData tutorialData;

    [Header("Prefabs")]
    [SerializeField] private GameObject playTypeSelectView;

    public void Destory()
    {
        Destroy(gameObject);
    }

    public MainScene_PlayTypeSelectView GeneratePlayTypeSelectView()
    {
        return Instantiate(playTypeSelectView, transform).GetComponent<MainScene_PlayTypeSelectView>();
    }

    public void Play(ProgressData.SlotType type)
    {
        progressData.slotType = type;

        Play();
    }

    public void Play()
    {
        Scene.Controller.SceneBuffer.Clear();

        if (progressData.CurrentPlayingScene == Scene.SceneType.None)
        {
            progressData.CurrentPlayingScene = Scene.SceneType.Stage1;

            tutorialData.IsStoryTutorial = true;

            Scene.Controller.AddSceneBuffer(Scene.GetSceneNameByType(Scene.SceneType.Stage1));
            Scene.Controller.LoadScene(Scene.TutorialScene);

            return;
        }

        Scene.Controller.AddSceneBuffer(Scene.GetSceneNameByType(progressData.CurrentPlayingScene));
        Scene.Controller.LoadScene(Scene.Story);
    }

    public void Delete(ProgressData.SlotType type)
    {
        progressData.slotType = type;

        progressData.CurrentPlayingScene = Scene.SceneType.None;
    }
}
