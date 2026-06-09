using UnityEngine;

public class Stage6_Manager : MonoBehaviour
{
    [Header("MonoBehavior")]
    [SerializeField] private Stage6_TimeManager timeManager;
    [SerializeField] private SceneFlowManager sceneFlowManager;

    private bool isEnd = false;
    
    public void DefeatGame()
    {
        if(!isEnd)
        {
            timeManager.StopTime();
            isEnd = true;
            sceneFlowManager.OnDefeat();
        }
    }

    public void VictoryGame()
    {
        if(!isEnd)
        {
            timeManager.StopTime();
            isEnd = false;
            sceneFlowManager.OnVictory();
        }
    }
}
