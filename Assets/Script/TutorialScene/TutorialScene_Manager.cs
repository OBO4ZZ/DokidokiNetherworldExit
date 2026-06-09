using UnityEngine;
using UnityEngine.UI;

public class TutorialScene_Manager : MonoBehaviour
{
    [SerializeField] private TutorialData tutorialData;

    [SerializeField] private Image tutorialImage;

    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private Button startButton;

    private Sprite[] tutorialImages;
    private int currentIndex;

    private void Awake()
    {
        tutorialImages = tutorialData.GetTutorialData(Scene.GetSceneTypeByName(Scene.Controller.SceneBuffer.Peek()));

        if (tutorialImages.Length <= 0) OnStart();
        
        if (Scene.Controller.playType == SceneController.PlayType.Gallery) tutorialImages = new Sprite[1] { tutorialImages[^1] };

        currentIndex = 0;
        OnIndexChange();
    }

    public void MoveRight()
    {
        if(currentIndex != tutorialImages.Length - 1)
        {
            currentIndex++;
            OnIndexChange();
        }
    }

    public void MoveLeft()
    {
        if (currentIndex != 0)
        {
            currentIndex--;
            OnIndexChange();
        }
    }

    public void OnStart()
    {
        if(tutorialData.IsStoryTutorial)
        {
            tutorialData.IsStoryTutorial = false;
            Scene.Controller.LoadScene(Scene.Story);
            return;
        }

        Scene.Controller.ProcessSceneBuffer();
    }

    private void OnIndexChange()
    {
        if(currentIndex <= 0) leftButton.gameObject.SetActive(false);
        else if(!leftButton.gameObject.activeSelf) leftButton.gameObject.SetActive(true);

        if (currentIndex >= tutorialImages.Length - 1)
        {
            rightButton.gameObject.SetActive(false);
        }
        else if (!rightButton.gameObject.activeSelf)
        {
            rightButton.gameObject.SetActive(true);
            
        }
        
        if(currentIndex >= tutorialImages.Length - 1)
        {
            startButton.gameObject.SetActive(true);
        }
        else if(startButton.gameObject.activeSelf)
        {
            startButton.gameObject.SetActive(false);
        }

        tutorialImage.sprite = tutorialImages[currentIndex];
    }
}
