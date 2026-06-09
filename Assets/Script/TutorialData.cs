using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "TutorialData", menuName = "Scriptable Objects/TutorialData")]
public class TutorialData : ScriptableObject
{
    [SerializeField] private Sprite[] Stage1;
    [SerializeField] private Sprite[] Stage2;
    [SerializeField] private Sprite[] Stage3;
    [SerializeField] private Sprite[] Stage4;
    [SerializeField] private Sprite[] Stage5;
    [SerializeField] private Sprite[] Stage6;
    [SerializeField] private Sprite[] Stage7;
    [SerializeField] private Sprite[] Story;

    public bool IsStoryTutorial = false;

    public Sprite[] GetTutorialData(Scene.SceneType sceneType)
    {
        if(IsStoryTutorial)
        {
            return Story; 
        }

        switch(sceneType)
        {
            case Scene.SceneType.Stage1:
                return Stage1;
            case Scene.SceneType.Stage2:
                return Stage2;
            case Scene.SceneType.Stage3:
                return Stage3;
            case Scene.SceneType.Stage4:
                return Stage4;
            case Scene.SceneType.Stage5:
                return Stage5;
            case Scene.SceneType.Stage6:
                return Stage6;
            case Scene.SceneType.Stage7:
                return Stage7;
            default:
                Debug.LogWarning("Unknown SceneType");
                return null;
        }
    }
}
