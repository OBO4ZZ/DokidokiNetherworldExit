using System;
using UnityEngine;

[Serializable]
public class Dialog
{
    public string Name;
    public string Line;

    public DialogType Type;

    public Scene.SceneType EnterStageType;

    public EndingType _EndingType;

    public Selection[] SelectionData;

    public Sprite Sprite;

    public int AffectionChange;

    public BackGround BackGroundSetting;
    public AudioClip SfxAudio;
    public AudioClip BgmAudio;
    public Illust IllustSetting;

    public float AfterDelay;

    public bool IsInputName;

    public bool IsProcessScene;

    [Serializable]
    public class Selection
    {
        public string Line;
        public int AffectionChange;

        public Dialog[] Dialogs;
    }

    [Serializable]
    public struct BackGround
    {
        public BackGroundShowType ShowType;
        public Sprite BackGroundImage;
        public float FadeDuration;
    }

    [Serializable]
    public enum BackGroundShowType
    {
        Off, Default, Fade
    }

    [Serializable]
    public struct Illust
    {
        public IllustShowType ShowType;
        public Sprite IllustImage;
        public float FadeDuration;
    }

    [Serializable]
    public enum IllustShowType
    { Off, Fade, FadeDestroy, FadeChange }

    [Serializable]
    public enum AudioPlayType
    {
        Off, Default
    }

    [Serializable]
    public enum DialogType
    { Default, EmptyName, Null }

    [Serializable]
    public enum EndingType
    { None, Ending1, Ending2 }
}

