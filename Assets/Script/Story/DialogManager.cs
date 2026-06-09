using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using Selection = Dialog.Selection;
using BackGround = Dialog.BackGround;
using UnityEngine.UI;
using DG.Tweening;

public class DialogManager : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] private ScriptData scriptData;
    [SerializeField] private DifficultyManager difficultyManager;
    [SerializeField] private ProgressData progressData;
    [SerializeField] private ArtGalleryData artGalleryData;

    [Header("MonoBehavior")]
    [SerializeField] private Canvas dialogCanvas;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Canvas backGroundCanvas;
    [SerializeField] private Canvas affectionCanvas;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private DifficultyController difficultyController;

    [Header("Prefab")]
    [SerializeField] private GameObject dialogViewPrefab;
    [SerializeField] private GameObject selectionViewPrefab;
    [SerializeField] private GameObject illustViewPrefab;
    [SerializeField] private GameObject nameInputViewPrefab;
    [SerializeField] private GameObject backGroundPrefab;
    [SerializeField] private GameObject sceneControllerPrefab;
    [SerializeField] private GameObject characterPrefab;
    [SerializeField] private AffectionEffectView affectionEffectViewPrefab;

    [Header("Character")]
    [SerializeField] private Image character;

    [Header("Writing Setting")]
    [SerializeField] private float normalWritingSpeed;
    [SerializeField] private float fastWritingSpeed;
    public SkipType _SkipType = SkipType.None;

    private float writingDelay;

    [Header("Difficulty Setting")]
    [SerializeField] private int normalBetweenHardLine;
    [SerializeField] private int easyBetweenNormalLine;

    [Header("Speical Words")]
    [SerializeField] private string PlayerName;

    private Queue<Chapter> chapterQueue;
    [HideInInspector] public LinkedList<Dialog> dialogDeque;

    private Chapter currentChapter;
    public Dialog currentDialog;

    private DialogView currentDialogView;
    private SelectionView currentSelectionView;
    private NameInputView currentNameInputView;
    private Queue<IllustView> currentIllustViewQueue;

    public static bool isAllowClick = true;

    private bool isWriting = false;
    private bool isSelecting = false;
    private bool isNameInputting = false;
    private bool isDelaying = false;
    private bool isIllust = false;

    private bool isShowingIllust = false;
    private Coroutine currentShowingIllustFadeCoroutine;

    private int affection = 3;
    private DifficultyManager.Difficulty difficulty;

    private int currentSelectionDialogLength = 0;

    public int Affection
    {
        get => affection;
        set
        {
            if (value - affection > 0) Instantiate(affectionEffectViewPrefab, affectionCanvas.transform).Initialize(AffectionEffectView.AffectionChangeType.Up);
            else if(value - affection < 0) Instantiate(affectionEffectViewPrefab, affectionCanvas.transform).Initialize(AffectionEffectView.AffectionChangeType.Down);
            
            affection = value;
            
            difficulty = GetDifficulty();
        }
    }

    private void Awake()
    {
        chapterQueue = new Queue<Chapter>();
        dialogDeque = new LinkedList<Dialog>();
        currentIllustViewQueue = new Queue<IllustView>();

        isAllowClick = true;

        if (Scene.Controller == null) Instantiate(sceneControllerPrefab);

        difficulty = GetDifficulty();

        InitializeChapterQueue();
        ProcessChapter();
        ProcessDialog();

        writingDelay = normalWritingSpeed;

        artGalleryData.Art31.IsUnlocked = true;
        artGalleryData.Art32.IsUnlocked = true;

        artGalleryData.SaveData();
    }

    private DifficultyManager.Difficulty GetDifficulty()
    {
        if (affection <= normalBetweenHardLine)
        {
            return DifficultyManager.Difficulty.Hard;
        }
        else if (affection <= easyBetweenNormalLine)
        {
            return DifficultyManager.Difficulty.Normal;
        }
        else
        {
            return DifficultyManager.Difficulty.Easy;
        }
    }

    private void ShowCharacter()
    {
        if (currentChapter.NormalCharacter == null)
        {
            character.color = new Color(character.color.r, character.color.g, character.color.b, 0);

            if(!currentChapter.IsHideAppearAnimation && character.sprite != null)
            {
                Image tempImage = Instantiate(characterPrefab, canvas.transform).GetComponent<Image>();

                tempImage.sprite = character.sprite;

                Color tempColor = Color.white;
                tempImage.DOKill();
                tempImage.color = tempColor;
                tempImage.DOFade(0, 0.5f);
            }
        }
        else character.color = new Color(character.color.r, character.color.g, character.color.b, 1);

        character.sprite = currentChapter.NormalCharacter;
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            OnMouseClick();
        }
    }

    public void OnSelection(Selection selection)
    {
        Affection += selection.AffectionChange;

        ShowCharacter();
        
        for(int index = selection.Dialogs.Length - 1; index >= 0; index--)
        {
            dialogDeque.AddFirst(selection.Dialogs[index]);
        }
        
        currentSelectionDialogLength += selection.Dialogs.Length;

        currentSelectionView.Destroy();
        isSelecting = false;

        ProcessDialog();
    }

    private void OnMouseClick()
    {
        if (isAllowClick)
        {
            if (!isSelecting && !isNameInputting)
            {
                if (!isWriting && !isDelaying && !isShowingIllust)
                {
                    if (isIllust) OnClickIllust();
                    else if (IsWriteEnd()) ProcessDialog();
                }
                else if (isShowingIllust)
                {
                    currentIllustViewQueue.Peek().GetComponent<Image>().DOKill();
                    currentIllustViewQueue.Peek().GetComponent<Image>().color = Color.white;

                    StopCoroutine(currentShowingIllustFadeCoroutine);

                    isShowingIllust = false;
                }
                else
                {
                    currentDialogView.Line.text = currentDialog.Line.Replace(PlayerName, scriptData.PlayerName);

                    isWriting = false;

                    //if (_SkipType == SkipType.Slow || _SkipType == SkipType.Fast) OnMouseClick();
                }
            }
        }
    }

    public void OnSubmitName(string name)
    {
        progressData.CurrentPlayerName = name;

        isNameInputting = false;

        Destroy(currentNameInputView.gameObject);

        ProcessDialog();
    }

    private void OnClickIllust()
    {
        isIllust = false;
        ProcessDialog();
    }
    
    private void ProcessChapter()
    {
        if(chapterQueue.Count > 0)
        {
            currentChapter = chapterQueue.Dequeue();

            foreach (Dialog item in currentChapter.Dialogs)
            {
                dialogDeque.AddLast(item);
            }
        }
        else
        {
            ProcessScene();
        }

        ShowCharacter();

        if(currentChapter.NormalCharacter != null && !currentChapter.IsHideAppearAnimation)
        {
            Color tempColor = Color.white;
            tempColor.a = 0;
            character.DOKill();
            character.color = tempColor;
            character.DOFade(1, 0.5f);
        }
    }

    private void ProcessDialog()
    {
        if(dialogDeque.Count == 0) ProcessChapter();

        currentDialog = dialogDeque.First.Value;

        Affection += currentDialog.AffectionChange;

        UpdateArtData(currentDialog);

        if(currentDialog.SfxAudio != null)
        {
            sfxAudioSource.clip = currentDialog.SfxAudio;
            sfxAudioSource.Play();
        }
        if(currentDialog.BgmAudio != null)
        {
            bgmAudioSource.clip = currentDialog.BgmAudio;
            bgmAudioSource.Play();
        }

        if(currentDialog.AffectionChange > 0) character.sprite = currentChapter.EasyCharacter;
        else if (currentDialog.AffectionChange < 0) character.sprite = currentChapter.HardCharacter;

        if (currentDialog.Sprite != null) character.sprite = currentDialog.Sprite;
        else if (character.sprite != currentChapter.NormalCharacter && character.sprite != currentChapter.EasyCharacter && character.sprite != currentChapter.HardCharacter)
        {
            ShowCharacter();
        }

        currentSelectionDialogLength--;
        if(currentSelectionDialogLength < 0)
        {
            currentSelectionDialogLength = 0;
            if(character.sprite != currentChapter.NormalCharacter) ShowCharacter();
        }

        dialogDeque.RemoveFirst();

        HandleBackGround(currentDialog.BackGroundSetting);
        
        GenerateDialogView(currentDialog);

        if (currentDialog.AfterDelay > 0) StartCoroutine(AfterDelay(currentDialog.AfterDelay));
    }

    private void UpdateArtData(Dialog dialog)
    {
        bool isEnding1 = dialog._EndingType == Dialog.EndingType.Ending1;
        bool isEnding2 = dialog._EndingType == Dialog.EndingType.Ending2;

        if (progressData.CurrentPlayType == ProgressData.PlayType.Default)
        {
            if (isEnding1) artGalleryData.Art29.IsUnlocked = true;
            else if (isEnding2) artGalleryData.Art30.IsUnlocked = true;
        }
        else if(progressData.CurrentPlayType == ProgressData.PlayType.Hard && (isEnding1 || isEnding2))
        {
            artGalleryData.Art33.IsUnlocked = true;
        }

        switch(dialog.EnterStageType)
        {
            case Scene.SceneType.Stage1:
                artGalleryData.Art1.IsUnlocked = true;
                artGalleryData.Art2.IsUnlocked = true;
                artGalleryData.Art3.IsUnlocked = true;
                break;
            case Scene.SceneType.Stage2:
                artGalleryData.Art4.IsUnlocked = true;
                artGalleryData.Art5.IsUnlocked = true;
                artGalleryData.Art6.IsUnlocked = true;
                break;
            case Scene.SceneType.Stage3:
                artGalleryData.Art7.IsUnlocked = true;
                artGalleryData.Art8.IsUnlocked = true;
                artGalleryData.Art9.IsUnlocked = true;
                break;
            case Scene.SceneType.Stage4:
                artGalleryData.Art10.IsUnlocked = true;
                artGalleryData.Art11.IsUnlocked = true;
                artGalleryData.Art12.IsUnlocked = true;
                break;
            case Scene.SceneType.Stage5:
                artGalleryData.Art13.IsUnlocked = true;
                artGalleryData.Art14.IsUnlocked = true;
                artGalleryData.Art15.IsUnlocked = true;
                break;
            case Scene.SceneType.Stage6:
                artGalleryData.Art16.IsUnlocked = true;
                artGalleryData.Art17.IsUnlocked = true;
                artGalleryData.Art18.IsUnlocked = true;
                break;
            case Scene.SceneType.Stage7:
                artGalleryData.Art19.IsUnlocked = true;
                artGalleryData.Art20.IsUnlocked = true;
                artGalleryData.Art21.IsUnlocked = true;
                break;
            default:
                break;
        }

        artGalleryData.SaveData();
    }

    private IEnumerator AfterDelay(float duration)
    {
        isDelaying = true;
        yield return new WaitForSeconds(duration);
        isDelaying = false;
    }

    private void HandleBackGround(BackGround backGround)
    {
        switch(backGround.ShowType)
        {
            case Dialog.BackGroundShowType.Off:
                break;
            case Dialog.BackGroundShowType.Default:
                Instantiate(backGroundPrefab, backGroundCanvas.transform).GetComponent<Image>().sprite = backGround.BackGroundImage;
                break;
            case Dialog.BackGroundShowType.Fade:
                Image currentObject = Instantiate(backGroundPrefab, backGroundCanvas.transform).GetComponent<Image>();
                currentObject.color = new Color(currentObject.color.r, currentObject.color.g, currentObject.color.b, 0);
                currentObject.sprite = backGround.BackGroundImage;
                currentObject.DOFade(1, backGround.FadeDuration);
                break;
        }
    }

    private void InitializeChapterQueue()
    {
        if (Scene.Controller.SceneBuffer.Count > 0)
        {
            InitializeChapterQueueBySceneController();

        }
        else
        {
            foreach(Chapter item in scriptData.Chapters)
            {
                chapterQueue.Enqueue(item);
            }
        }
    }

    private void InitializeChapterQueueBySceneController()
    {
        switch (Scene.Controller.SceneBuffer.Peek())
        {
            case Scene.Stage1:
                chapterQueue.Enqueue(scriptData.Chapters[0]);
                chapterQueue.Enqueue(scriptData.Chapters[1]);
                chapterQueue.Enqueue(scriptData.Chapters[2]);
                chapterQueue.Enqueue(scriptData.Chapters[3]);
                chapterQueue.Enqueue(scriptData.Chapters[4]);
                chapterQueue.Enqueue(scriptData.Chapters[5]);
                chapterQueue.Enqueue(scriptData.Chapters[6]);
                chapterQueue.Enqueue(scriptData.Chapters[7]);
                chapterQueue.Enqueue(scriptData.Chapters[8]);
                chapterQueue.Enqueue(scriptData.Chapters[9]);
                chapterQueue.Enqueue(scriptData.Chapters[10]);
                chapterQueue.Enqueue(scriptData.Chapters[11]);
                chapterQueue.Enqueue(scriptData.Chapters[12]);
                chapterQueue.Enqueue(scriptData.Chapters[13]);
                chapterQueue.Enqueue(scriptData.Chapters[14]);
                break;
            case Scene.Stage2:
                chapterQueue.Enqueue(scriptData.Chapters[8+7]);
                chapterQueue.Enqueue(scriptData.Chapters[9+7]);
                chapterQueue.Enqueue(scriptData.Chapters[10 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[11 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[12 + 7]);
                break;
            case Scene.Stage3:
                chapterQueue.Enqueue(scriptData.Chapters[13 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[14 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[15 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[16 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[17 + 7]);
                break;
            case Scene.Stage4:
                chapterQueue.Enqueue(scriptData.Chapters[18 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[19 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[20 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[21 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[22 + 7]);
                break;
            case Scene.Stage5:
                chapterQueue.Enqueue(scriptData.Chapters[23 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[24 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[25 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[26 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[27 + 7]);
                break;
            case Scene.Stage6:
                chapterQueue.Enqueue(scriptData.Chapters[28 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[29 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[30 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[31 + 7]);
                break;
            case Scene.Stage7:
                chapterQueue.Enqueue(scriptData.Chapters[32 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[33 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[34 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[35 + 7]);
                break;
            case Scene.Ending:
                chapterQueue.Enqueue(scriptData.Chapters[36 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[37 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[38 + 7]);
                chapterQueue.Enqueue(scriptData.Chapters[39 + 7]);
                break;
        }
    }

    private void GenerateDialogView(Dialog dialog)
    {
        if(currentDialogView != null) Destroy(currentDialogView.gameObject);

        if (currentDialog.Type == Dialog.DialogType.Null) return;

        currentDialogView = Instantiate(dialogViewPrefab, dialogCanvas.transform).GetComponent<DialogView>();
        isWriting = true;

        if (dialog.Type == Dialog.DialogType.EmptyName)
        {
            currentDialogView.HideName();
            currentDialogView.SetMiddleLine();
        }
        else
        {
            currentDialogView.Name.text = dialog.Name;
            currentDialogView.SetDefaultLine();
        }
        
        currentDialogView.Line.text = "";

        StartCoroutine(ProcessText(dialog.Line.Replace(PlayerName, scriptData.PlayerName)));
    }

    private IEnumerator ProcessText(string dialogString, int progress = 1)
    {
        yield return new WaitForSeconds(writingDelay);
        
        if (isWriting != false)
        {
            if (progress < dialogString.Length)
            {
                currentDialogView.Line.text = dialogString.Substring(0, progress+1);
                StartCoroutine(ProcessText(dialogString, progress + 1));
            }
            else
            {
                isWriting = false;
                if (_SkipType == SkipType.Slow || _SkipType == SkipType.Fast) OnMouseClick();
            }
        }
    }

    private bool IsWriteEnd()
    {
        if (currentDialog.IsProcessScene)
        {
            isAllowClick = false;
            ProcessScene();

            return false;
        }

        if (currentDialog.SelectionData.Length > 0)
        {
            currentSelectionView = Instantiate(selectionViewPrefab, dialogCanvas.transform).GetComponent<SelectionView>();

            currentSelectionView.dialogManager = this;
            currentSelectionView.GenerateSelectionButton(currentDialog.SelectionData);

            isSelecting = true;

            return false;
        }

        if(currentDialog.IsInputName)
        {
            currentNameInputView = Instantiate(nameInputViewPrefab, dialogCanvas.transform).GetComponent<NameInputView>();

            currentNameInputView.dialogManager = this;

            isNameInputting = true;

            return false;
        }

        switch (currentDialog.IllustSetting.ShowType)
        {
            case Dialog.IllustShowType.Off:
                return true;
            case Dialog.IllustShowType.FadeDestroy:
                currentIllustViewQueue.Dequeue().GetComponent<Image>().DOFade(0, currentDialog.IllustSetting.FadeDuration);
                return true;
            case Dialog.IllustShowType.FadeChange:
                currentIllustViewQueue.Dequeue().GetComponent<Image>().DOFade(0, currentDialog.IllustSetting.FadeDuration);
                GenerateIllustView();
                return false;
            case Dialog.IllustShowType.Fade:
                GenerateIllustView();
                return false;
        }

        return true;
    }

    private void ProcessScene()
    {
        if(!Scene.Controller.IsSceneMoving)
        {
            difficultyController.SetDifficulty(GetDifficulty());

            if (Scene.Controller.SceneBuffer.Peek() != Scene.Ending) Scene.Controller.LoadScene(Scene.TutorialScene);
            else Scene.Controller.ProcessSceneBuffer();
        }
        
    }

    private void GenerateIllustView()
    {
        Destroy(currentDialogView.gameObject);

        IllustView temp = Instantiate(illustViewPrefab, canvas.transform).GetComponent<IllustView>();
        Image tempColor = temp.GetComponent<Image>();

        tempColor.sprite = currentDialog.IllustSetting.IllustImage;
        
        currentIllustViewQueue.Enqueue(temp);
        
        tempColor.color = new Color(tempColor.color.r, tempColor.color.g, tempColor.color.b, 0);
        tempColor.DOFade(1, currentDialog.IllustSetting.FadeDuration);

        currentShowingIllustFadeCoroutine = StartCoroutine(IllustFadeDelay(currentDialog.IllustSetting.FadeDuration));

        isShowingIllust = true;
        isIllust = true;
    }

    private IEnumerator IllustFadeDelay(float duration)
    {
        yield return new WaitForSeconds(duration);

        isShowingIllust = false;
    }

    public void SetSkipTypeToNone()
    {
        writingDelay = normalWritingSpeed;
        _SkipType = SkipType.None;
    }

    public void SetSkipTypeToSlow()
    {
        writingDelay = normalWritingSpeed;
        _SkipType = SkipType.Slow;
        OnMouseClick();
    }

    public void SetSkipTypeToFast()
    {
        writingDelay = fastWritingSpeed;
        _SkipType = SkipType.Fast;
        OnMouseClick();
    }

    public enum SkipType
    {
        None, Slow, Fast
    }
}
