using System.Collections;
using System.Text.RegularExpressions;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Stage5_Manager : MonoBehaviour
{
    [Header("Script")]
    [SerializeField] private Stage5_ScriptData scriptData;

    [Header("Scriptable")]
    [SerializeField] private DifficultyManager difficultyManager;

    [Header("Prefab")]
    [SerializeField] private GameObject inputFieldPrefab;
    [SerializeField] private GameObject dialogViewPrefab;

    [Header("MonoBehavior")]
    [SerializeField] private Canvas dialogCanvas;
    [SerializeField] private Canvas canvas;
    [SerializeField] private TextMeshProUGUI currentScriptText;
    [SerializeField] private Image head;
    [SerializeField] private SceneFlowManager sceneFlowManager;

    [Header("Difficulty")]
    [SerializeField] private float hardTimeLimit;
    [SerializeField] private float normalTimeLimit;
    [SerializeField] private float easyTimeLimit;

    [Header("Visual")]
    [SerializeField] private Color defaultHeadColor;
    [SerializeField] private Color changeHeadColor;
    [SerializeField] private Color defaultStringColor;
    [SerializeField] private Color fittingStringColor;

    [Header("Dialog Setting")]
    [SerializeField] private float writingDelay;
    [SerializeField] private string opponentName;

    private int currentScriptIndex;
    private Stage5_InputFieldManager inputFieldTextManager;
    private float timeLimit;
    private Coroutine currentCoroutine;

    private DialogView currentDialogView;

    private bool isOpponentWriting = false;
    private bool isInputting = false;

    private void Awake()
    {
        GameStart();
    }

    public void GameStart()
    {
        switch(difficultyManager.Stage5)
        {
            case DifficultyManager.Difficulty.Easy:
                timeLimit = easyTimeLimit;
                break;
            case DifficultyManager.Difficulty.Normal:
                timeLimit = normalTimeLimit;
                break;
            case DifficultyManager.Difficulty.Hard:
                timeLimit = hardTimeLimit;
                break;
            default:
                Debug.LogError("This difficulty type does not exist");
                break;
        }

        currentScriptIndex = -1;
        currentScriptText.color = defaultStringColor;

        NextScript();
    }

    private void Victory()
    {
        sceneFlowManager.OnVictory();
    }

    private void Defeat()
    {
        sceneFlowManager.OnDefeat();
    }

    private void Update()
    {
        HandleInputFieldColor();

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return))
        {
            OnMouseClick();
        }
    }

    private void OnMouseClick()
    {
        if (isOpponentWriting)
        {
            currentDialogView.Line.text = scriptData.Dialogs[currentScriptIndex].Line;

            isOpponentWriting = false;
        }
        else if (!isInputting && !isOpponentWriting) NextScript();
    }

    private void HandleInputFieldColor()
    {
        if(inputFieldTextManager != null)
        {
            if (inputFieldTextManager.InputText.text == currentScriptText.text)
            {
                currentScriptText.color = fittingStringColor;
            }
            else
            {
                currentScriptText.color = defaultStringColor;
            }
        }
    }

    public void OnSumbit(string currentInput)
    {
        if (currentScriptText.text == currentInput)
        {
            isInputting = false;
        }
        else
        {
            InitializeInputField();
        }
    }

    private void NextScript()
    {
        currentScriptIndex++;

        if(currentCoroutine != null) StopCoroutine(currentCoroutine);

        if (currentScriptIndex >= scriptData.Dialogs.Length) Victory();
        else
        {
            switch(scriptData.Dialogs[currentScriptIndex].Type)
            {
                case Stage5_Dialog.DialogType.Player:
                    currentScriptText.gameObject.SetActive(true);
                    if (currentDialogView != null) Destroy(currentDialogView.gameObject);
                    ApplyInputField(scriptData.Dialogs[currentScriptIndex].Line);
                    break;
                case Stage5_Dialog.DialogType.Opponent:
                    currentScriptText.gameObject.SetActive(false);
                    head.DOKill();
                    head.color = defaultHeadColor;
                    ApplyDialog(scriptData.Dialogs[currentScriptIndex].Line);
                    break;
            }
        }
    }

    private void ApplyDialog(string line)
    {
        isOpponentWriting = true;

        if(currentDialogView != null) Destroy(currentDialogView.gameObject);
        if (inputFieldTextManager != null) Destroy(inputFieldTextManager.gameObject);

        currentDialogView = Instantiate(dialogViewPrefab, dialogCanvas.transform).GetComponent<DialogView>();
        currentDialogView.SetDefaultLine();

        currentDialogView.Name.text = opponentName;

        currentDialogView.Line.text = "";

        StartCoroutine(ProcessText(line));
    }

    private void ApplyInputField(string line)
    {
        InitializeInputField();

        isInputting = true;

        currentScriptText.text = line;
        currentCoroutine = StartCoroutine(StartTimeLimit(currentScriptText.text.Length * timeLimit));
    }

    private IEnumerator ProcessText(string dialogString, int progress = 1)
    {
        yield return new WaitForSeconds(writingDelay);

        if (isOpponentWriting != false)
        {
            if (progress < dialogString.Length)
            {
                currentDialogView.Line.text = dialogString.Substring(0, progress + 1);
                StartCoroutine(ProcessText(dialogString, progress + 1));
            }
            else
            {
                isOpponentWriting = false;
            }
        }
    }

    private IEnumerator StartTimeLimit(float currentTime)
    {
        head.DOKill();
        head.color = defaultHeadColor;
        
        head.DOColor(changeHeadColor, currentTime);
        
        yield return new WaitForSeconds(currentTime);
        
        Defeat();
    }

    private void InitializeInputField()
    {
        if(inputFieldTextManager != null) Destroy(inputFieldTextManager.gameObject);

        inputFieldTextManager = Instantiate(inputFieldPrefab, canvas.transform).GetComponent<Stage5_InputFieldManager>();
        inputFieldTextManager.transform.SetAsLastSibling();
        
        inputFieldTextManager.Manager = this;
    }
}