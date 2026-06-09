using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainScene_SlotDeleteButton : MonoBehaviour
{
    public ProgressData.SlotType SlotType;
    [SerializeField] private MainScene_StartButton startButton;    

    public void OnClick()
    {
        startButton.Delete(SlotType);
    }
}
