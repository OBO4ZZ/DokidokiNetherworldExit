using System;
using UnityEngine;
using UnityEngine.UI;

public class GameGalleryScene_Button : MonoBehaviour
{
    [SerializeField] private Canvas canvas;

	[Header("Move Scene")]
    public Scene.SceneType moveSceneType;

    [Header("Image")]
    [SerializeField] private Sprite unlockImage;
    [SerializeField] private Sprite lockImage;

    [Header("Prefabs")]
    [SerializeField] private GameObject chooseViewPrefab;

    private bool isUnlock;

    public bool IsUnlock
    {
        set
        {
            isUnlock = value;

            if (isUnlock) GetComponent<Image>().sprite = unlockImage;
            else GetComponent<Image>().sprite = lockImage;
        }
    }

    public void ChooseDifficulty()
    {
        if (isUnlock)
        {
            if(Scene.Controller.playType == SceneController.PlayType.Gallery)
            {
                Instantiate(chooseViewPrefab, canvas.transform).GetComponent<GameGalleryScene_ChooseView>().SceneType = moveSceneType;
            }
            else if(Scene.Controller.playType == SceneController.PlayType.Default)
            {
                Scene.Controller.AddSceneBuffer(Scene.GetSceneNameByType(moveSceneType));
                Scene.Controller.LoadScene(Scene.Story);
            }
        }
    }
}
