using System;
using UnityEngine;

public static class Scene
{
    public const string Stage1 = "StageScene1";
    public const string Stage2 = "StageScene2";
    public const string Stage3 = "StageScene3";
    public const string Stage4 = "StageScene4";
    public const string Stage5 = "StageScene5";
    public const string Stage6 = "StageScene6";
    public const string Stage7 = "StageScene7";
    public const string Ending = "EndingScene";
    public const string Story = "StoryScene";
    public const string Main = "MainScene";
    public const string Gallery = "GalleryScene";
    public const string GameGallery = "GameGalleryScene";
    public const string ArtGallery = "ArtGalleryScene";
    public const string TutorialScene = "TutorialScene";
    public static SceneController Controller { get; set; }

    public static string GetSceneNameByType(SceneType type)
    {
        switch (type)
        {
            case SceneType.Stage1:
                return Stage1;
            case SceneType.Stage2:
                return Stage2;
            case SceneType.Stage3:
                return Stage3;
            case SceneType.Stage4:
                return Stage4;
            case SceneType.Stage5:
                return Stage5;
            case SceneType.Stage6:
                return Stage6;
            case SceneType.Stage7:
                return Stage7;
            case SceneType.Ending:
                return Ending;
            default:
                return "Null";
        }
    }

    public static SceneType GetSceneTypeByName(string sceneName)
    {
        switch (sceneName)
        {
            case Stage1:
                return SceneType.Stage1;
            case Stage2:
                return SceneType.Stage2;
            case Stage3:
                return SceneType.Stage3;
            case Stage4:
                return SceneType.Stage4;
            case Stage5:
                return SceneType.Stage5;
            case Stage6:
                return SceneType.Stage6;
            case Stage7:
                return SceneType.Stage7;
            case Ending:
                return SceneType.Ending;
            default:
                return SceneType.None;
        }
    }

    [Serializable]
    public enum SceneType
    {
        None, Stage1, Stage2, Stage3, Stage4, Stage5, Stage6, Stage7, Ending
    }
}
