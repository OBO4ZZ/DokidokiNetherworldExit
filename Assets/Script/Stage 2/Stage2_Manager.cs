using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Stage2_Manager : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] private Stage2_KeyManager keyManager;
    [SerializeField] private DifficultyManager difficultyManager;

    [Header("Doll Number")]
    [SerializeField] private int dollNumber;

    [Header("Default")]
    [SerializeField] private Vector2 defaultPosition;
    [SerializeField] private float defaultScale;

    [Header("Increase Rate")]
    [SerializeField] private float positionIncrement;
    readonly private float defaultPositionIncrementMultiply = 0.1f;
    [SerializeField] private Vector2 positionIncreaseRate;
    
    [SerializeField] private float scaleIncrement;

    [Header("MonoBehavior")]
    [SerializeField] private GameObject dollPrefab;
    [SerializeField] private Canvas canvas;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Slider timerSlide;
    [SerializeField] private SceneFlowManager sceneFlowManager;
    [SerializeField] private Stage2_AudioManager audioManager;

    [Header("Difficulty")]
    [SerializeField] private float time;
    [SerializeField] private int easyGoal;
    [SerializeField] private int normalGoal;
    [SerializeField] private int hardGoal;

    private Stage2_Doll[] dolls;
    private RectTransform[] dollRectTransforms;

    private Vector2[] dollPositions;
    private float[] dollScales;

    private int score;
    private int goalScore;

    readonly private int failDecreaseRate = 3;
    readonly private int succesIncreaseRate = 1;

    private float maxTime;

    public int Score
    {
        get { return score; }
        private set
        {
            if (value >= 0)
            {
                score = value;
                
                if(score >= goalScore) VictoryGame();
            }
            else score = 0;

            scoreText.text = score.ToString() + " / " + goalScore.ToString();
        }
    }

    private void Awake()
    {
        SetGoal();

        Score = 0;
        maxTime = time;
        
        StartCoroutine(ReduceTime());
    }

    private void SetGoal()
    {
        switch (difficultyManager.Stage2)
        {
            case DifficultyManager.Difficulty.Easy:
                goalScore = easyGoal;
                break;
            case DifficultyManager.Difficulty.Normal:
                goalScore = normalGoal;
                break;
            case DifficultyManager.Difficulty.Hard:
                goalScore = hardGoal;
                break;
        }
    }

    private IEnumerator ReduceTime()
    {
        timerSlide.value = time / maxTime;

        yield return new WaitForSeconds(1);
        
        time--;

        if (time <= 0) DefeatGame();
        else StartCoroutine(ReduceTime());
    }
    public void DefeatGame()
    {
        sceneFlowManager.OnDefeat();
    }

    private void VictoryGame()
    {
        StopCoroutine(ReduceTime());
        sceneFlowManager.OnVictory();
    }


    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        Initialize();
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(keyManager.LeftKey))
        {
            if (dolls[^1].Type == Stage2_Doll.DollType.Left) Succes();
            else Fail();
        }
        if (Input.GetKeyDown(keyManager.RightKey))
        {
            if (dolls[^1].Type == Stage2_Doll.DollType.Right) Succes();
            else Fail();
        }
        if (Input.GetKeyDown(keyManager.DownKey))
        {
            if (dolls[^1].Type == Stage2_Doll.DollType.DownLeft || dolls[^1].Type == Stage2_Doll.DollType.DownRight)
            {
                Succes();
            }
            else Fail();
        }
    }

    private void Succes()
    {
        Score += succesIncreaseRate;
        
        audioManager.PlaySucces();
        
        PullDolls(true);
    }

    private void Fail()
    {
        Score -= failDecreaseRate;

        audioManager.PlayFail();

        PullDolls(false);
    }

    private void Initialize()
    {
        dollPositions = new Vector2[dollNumber];
        dollScales = new float[dollNumber];

        dollPositions[0] = defaultPosition;
        dollScales[0] = defaultScale;

        for(int index = 1; index < dollNumber; index++)
        {
            positionIncreaseRate *= (1 + positionIncrement * defaultPositionIncrementMultiply);
            dollPositions[index] = dollPositions[index-1] - positionIncreaseRate;
            dollScales[index] = dollScales[index-1] * scaleIncrement;
        }

        dolls = new Stage2_Doll[dollNumber];
        dollRectTransforms = new RectTransform[dollNumber];

        for (int index = 0; index < dollNumber; index++)
        {
            GenerateDoll(index);
            dollRectTransforms[index].SetAsLastSibling();
        }

        dolls[^1].IsShow = true;
    }

    private RectTransform SetDollTransform(Stage2_Doll target, int index)
    {
        RectTransform transform = target.GetComponent<RectTransform>();

        transform.anchoredPosition = dollPositions[index];
        transform.localScale = dollScales[index] * Vector3.one;

        return transform;
    }

    private void PullDolls(bool isSucces)
    {
        dolls[dollNumber - 1].Clear(isSucces);
        
        for(int index = dollNumber - 2; index >= 0; index--)
        {

            dollRectTransforms[index].anchoredPosition = dollPositions[index + 1];
            dollRectTransforms[index].localScale = Vector3.one * dollScales[index + 1];

            dolls[index + 1] = dolls[index];
            dollRectTransforms[index + 1] = dollRectTransforms[index];
        }

        dolls[^1].IsShow = true;

        GenerateDoll(0);
        dollRectTransforms[0].SetAsFirstSibling();
    }

    private void GenerateDoll(int index)
    {
        dolls[index] = Instantiate(dollPrefab, canvas.transform).GetComponent<Stage2_Doll>();
        dollRectTransforms[index] = SetDollTransform(dolls[index], index);

        dolls[index].AudioManager = audioManager;
        dolls[index].Manager = this;
    }
}