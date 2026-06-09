using System;
using TMPro;
using UnityEngine;
using SceneType = Scene.SceneType;

[CreateAssetMenu(fileName = "ProgressData", menuName = "Scriptable Objects/ProgressData")]
public class ProgressData : ScriptableObject
{
    [Header("Slot1")]
    [SerializeField] private SceneType slot1CurrentPlayingScene;
    [SerializeField] private PlayType slot1PlayType;

    [Header("Slot2")]
    [SerializeField] private SceneType slot2CurrentPlayingScene;
    [SerializeField] private PlayType slot2PlayType;

    [Header("Slot3")]
    [SerializeField] private SceneType slot3CurrentPlayingScene;
    [SerializeField] private PlayType slot3PlayType;

    [Header("Etc")]
    [SerializeField] private SceneType maxClearedScene;
    [SerializeField] private ScriptData scriptData;

    private SlotType _slotType;

    public SlotType slotType
    {
        get => _slotType;
        set
        {
            _slotType = value;

            switch(value)
            {
                case SlotType.Slot1:
                    scriptData.PlayerName = slot1Name;
                    break;
                case SlotType.Slot2:
                    scriptData.PlayerName = slot2Name;
                    break;
                case SlotType.Slot3:
                    scriptData.PlayerName = slot3Name;
                    break;
            }
        }
    }

    [SerializeField] private string slot1Name;
    [SerializeField] private string slot2Name;
    [SerializeField] private string slot3Name;

    public string CurrentPlayerName
    {
        set
        {
            switch(_slotType)
            {
                case SlotType.Slot1:
                    scriptData.PlayerName = value;
                    slot1Name = value;
                    SaveData();
                    break;
                case SlotType.Slot2:
                    scriptData.PlayerName = value;
                    slot2Name = value;
                    SaveData();
                    break;
                case SlotType.Slot3:
                    scriptData.PlayerName = value;
                    slot3Name = value;
                    SaveData();
                    break;
            }
        }
    }

    public SceneType CurrentPlayingScene
    {
        set
        {
            switch(slotType)
            {
                case SlotType.Slot1:
                    slot1CurrentPlayingScene = value;
                    break;
                case SlotType.Slot2:
                    slot2CurrentPlayingScene = value;
                    break;
                case SlotType.Slot3:
                    slot3CurrentPlayingScene = value;
                    break;
            }
            SaveData();
        }
        get
        {
            switch(slotType)
            {
                case SlotType.Slot1:
                    return slot1CurrentPlayingScene;
                case SlotType.Slot2:
                    return slot2CurrentPlayingScene;
                case SlotType.Slot3:
                    return slot3CurrentPlayingScene;
                default:
                    return 0;
            }
        }
    }

    public PlayType CurrentPlayType
    {
        set
        {
            switch(slotType)
            {
                case SlotType.Slot1:
                    slot1PlayType = value;
                    break;
                case SlotType.Slot2:
                    slot2PlayType = value;
                    break;
                case SlotType.Slot3:
                    slot3PlayType = value;
                    break;
            }
        }
        get
        {
            switch (slotType)
            {
                case SlotType.Slot1:
                    return slot1PlayType;
                case SlotType.Slot2:
                    return slot2PlayType;
                case SlotType.Slot3:
                    return slot3PlayType;
                default:
                    Debug.LogError("Unknown playType");
                    return 0;
            }
        }
    }

    public SceneType MaxClearedScene
    {
        private set
        {
            maxClearedScene = value;
            SaveData();
        }
        get
        {
            return maxClearedScene;
        }
    }

    public SlotDataType SlotData
    {
        get
        {
            SlotDataType temp = new();

            if (slot1CurrentPlayingScene != SceneType.None)
            {
                temp.Slot1 = true;
                temp.Slot1PlayingScene = slot1CurrentPlayingScene;
                temp.Slot1PlayType = slot1PlayType;
            }
            else temp.Slot1 = false;

            if (slot2CurrentPlayingScene != SceneType.None)
            {
                temp.Slot2 = true;
                temp.Slot2PlayingScene = slot2CurrentPlayingScene;
                temp.Slot2PlayType = slot2PlayType;
            }
            else temp.Slot2 = false;

            if (slot3CurrentPlayingScene != SceneType.None)
            {
                temp.Slot3 = true;
                temp.Slot3PlayingScene = slot3CurrentPlayingScene;
                temp.Slot3PlayType = slot3PlayType;
            }
            else temp.Slot3 = false;

            return temp;
        }
    }

    private void OnEnable()
    {
        LoadData();
    }

    private void LoadData()
    {
        if (PlayerPrefs.HasKey("Slot1CurrentPlayingScene"))
        {
            slot1CurrentPlayingScene = (SceneType)PlayerPrefs.GetInt("Slot1CurrentPlayingScene");
        }
        else slot1CurrentPlayingScene = SceneType.None;

        if (PlayerPrefs.HasKey("Slot1PlayType"))
        {
            slot1PlayType = (PlayType)PlayerPrefs.GetInt("Slot1PlayType");
        }
        else slot1PlayType = PlayType.Default;

        if (PlayerPrefs.HasKey("Slot1CurrentName"))
        {
            slot1Name = PlayerPrefs.GetString("Slot1CurrentName");
        }
        else slot1Name = "PlayerName";

        //============================================================================================================================================================

        if (PlayerPrefs.HasKey("Slot2CurrentPlayingScene"))
        {
            slot2CurrentPlayingScene = (SceneType)PlayerPrefs.GetInt("Slot2CurrentPlayingScene");
        }
        else slot2CurrentPlayingScene = SceneType.None;

        if (PlayerPrefs.HasKey("Slot2PlayType"))
        {
            slot2PlayType = (PlayType)PlayerPrefs.GetInt("Slot2PlayType");
        }
        else slot2PlayType = PlayType.Default;

        if (PlayerPrefs.HasKey("Slot2CurrentName"))
        {
            slot2Name = PlayerPrefs.GetString("Slot2CurrentName");
        }
        else slot2Name = "PlayerName";

        //============================================================================================================================================================

        if (PlayerPrefs.HasKey("Slot3CurrentPlayingScene"))
        {
            slot3CurrentPlayingScene = (SceneType)PlayerPrefs.GetInt("Slot3CurrentPlayingScene");
        }
        else slot3CurrentPlayingScene = SceneType.None;

        if (PlayerPrefs.HasKey("Slot3PlayType"))
        {
            slot3PlayType = (PlayType)PlayerPrefs.GetInt("Slot3PlayType");
        }
        else slot3PlayType = PlayType.Default;

        if (PlayerPrefs.HasKey("Slot3CurrentName"))
        {
            slot3Name = PlayerPrefs.GetString("Slot3CurrentName");
        }
        else slot3Name = "PlayerName";


        if (PlayerPrefs.HasKey("MaxClearedScene")) maxClearedScene = (SceneType)PlayerPrefs.GetInt("MaxClearedScene");
        else maxClearedScene = SceneType.None;
    }

    public void SetMaxClearedScene(string sceneName)
    {
        if((int)MaxClearedScene < (int)Scene.GetSceneTypeByName(sceneName)) MaxClearedScene = Scene.GetSceneTypeByName(sceneName);
    }

    public void SetCurrentPlayingScene(string sceneName)
    {
        CurrentPlayingScene = Scene.GetSceneTypeByName(sceneName);
    }

    public void SaveData()
    {
        switch(slotType)
        {
            case SlotType.Slot1:
                PlayerPrefs.SetInt("Slot1CurrentPlayingScene", (int)slot1CurrentPlayingScene);
                PlayerPrefs.SetInt("Slot1PlayType", (int)slot1PlayType);
                PlayerPrefs.SetString("Slot1CurrentName", scriptData.PlayerName);
                break;
            case SlotType.Slot2:
                PlayerPrefs.SetInt("Slot2CurrentPlayingScene", (int)slot2CurrentPlayingScene);
                PlayerPrefs.SetInt("Slot2PlayType", (int)slot2PlayType);
                PlayerPrefs.SetString("Slot2CurrentName", scriptData.PlayerName);
                break;
            case SlotType.Slot3:
                PlayerPrefs.SetInt("Slot3CurrentPlayingScene", (int)slot3CurrentPlayingScene);
                PlayerPrefs.SetInt("Slot3PlayType", (int)slot3PlayType);
                PlayerPrefs.SetString("Slot3CurrentName", scriptData.PlayerName);
                break;
        }

        PlayerPrefs.SetInt("MaxClearedScene", (int)maxClearedScene);
    }

    [Serializable]
    public enum SlotType
    { Slot1, Slot2, Slot3 }

    [Serializable]
    public enum PlayType
    { Default, Hard}

    [Serializable]
    public struct SlotDataType
    { 
        public bool Slot1;
        public SceneType Slot1PlayingScene;
        public PlayType Slot1PlayType;

        public bool Slot2;
        public SceneType Slot2PlayingScene;
        public PlayType Slot2PlayType;

        public bool Slot3;
        public SceneType Slot3PlayingScene;
        public PlayType Slot3PlayType;
    }
}
