using TMPro;
using UnityEngine;

public class MainScene_SlotButton : MonoBehaviour
{
    [Header("Type")]
    public ProgressData.SlotType SlotType;

    [Header("MonoBehavior")]
    [SerializeField] private MainScene_StartButton startButton;
    [SerializeField] private TextMeshProUGUI buttonText;

    private bool isNew = false;

    private void Awake()
    {
        Sync();
    }

    public void Sync()
    {
        
        switch (SlotType)
        {
            case ProgressData.SlotType.Slot1:
                SyncPlayType(startButton.progressData.SlotData.Slot1PlayType);
                InitializeButtonText(startButton.progressData.SlotData.Slot1PlayingScene);
                break;
            case ProgressData.SlotType.Slot2:
                SyncPlayType(startButton.progressData.SlotData.Slot2PlayType);
                InitializeButtonText(startButton.progressData.SlotData.Slot2PlayingScene);
                break;
            case ProgressData.SlotType.Slot3:
                SyncPlayType(startButton.progressData.SlotData.Slot3PlayType);
                InitializeButtonText(startButton.progressData.SlotData.Slot3PlayingScene);
                break;
        }
    }

    private void SyncPlayType(ProgressData.PlayType type)
    {
        switch (type)
        {
            case ProgressData.PlayType.Default:
                buttonText.text = "NORMAL-";
                break;
            case ProgressData.PlayType.Hard:
                buttonText.text = "HARD-";
                break;
        }
    }
    
    private void InitializeButtonText(Scene.SceneType sceneType)
    {
        switch (sceneType)
        {
            case Scene.SceneType.None:
                buttonText.text = "New";
                isNew = true;
                break;
            case Scene.SceneType.Stage1:
                buttonText.text += "Stage1";
                break;
            case Scene.SceneType.Stage2:
                buttonText.text += "Stage2";
                break;
            case Scene.SceneType.Stage3:
                buttonText.text += "Stage3";
                break;
            case Scene.SceneType.Stage4:
                buttonText.text += "Stage4";
                break;
            case Scene.SceneType.Stage5:
                buttonText.text += "Stage5";
                break;
            case Scene.SceneType.Stage6:
                buttonText.text += "Stage6";
                break;
            case Scene.SceneType.Stage7:
                buttonText.text += "Stage7";
                break;
            case Scene.SceneType.Ending:
                buttonText.text += "Cleared!";
                break;
        }
    }

    public void OnClick()
    {
        startButton.progressData.slotType = SlotType;

        if (isNew) startButton.GeneratePlayTypeSelectView().StartButton = startButton;
        else startButton.Play();
        
    }
}
