using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Stage6_TimeManager : MonoBehaviour
{
    [Header("Time")]
    [SerializeField] private float time;

    [Header("MonoBehavior")]
    [SerializeField] private Stage6_Manager manager;
    [SerializeField] private TextMeshProUGUI timeText;

    private bool isTimeStopped = false;

    private float maxTime;

    private void Awake()
    {
        maxTime = time;
        
        timeText.text = time.ToString();

        StartCoroutine(ReduceTime());
    }

    private IEnumerator ReduceTime()
    {
        yield return new WaitForSeconds(1f);

        if(!isTimeStopped)
        {
            time--;
            
            if (time <= 0) manager.VictoryGame();
            else
            {
                timeText.text = time.ToString();
                StartCoroutine(ReduceTime());
            }

        }

    }

    public void StopTime()
    {
        isTimeStopped = true;
    }
}
