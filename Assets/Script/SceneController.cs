using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [HideInInspector] public Queue<string> SceneBuffer;

    [Header("Prefabs")]
    public PlayType playType;

    [Header("Prefabs")]
    [SerializeField] private GameObject loadingPrefab;

    [Header("DontDestroy Datas")]
    [SerializeField] private DifficultyManager difficultyManager;
    [SerializeField] private ScriptData scriptData;
    [SerializeField] private ArtGalleryData artGalleryData;
    [SerializeField] private ProgressData progressData;
    [SerializeField] private AudioMixer audioMixer;

    private LoadingManager currentloading;

    private string currentScene;

    public bool IsSceneMoving = false;

    public string CurrentScene => currentScene;

    private void Awake()
    {
        SceneBuffer = new Queue<string>();
        
        Scene.Controller= this;

        currentScene = SceneManager.GetActiveScene().name;

        DontDestroyOnLoad(gameObject);
    }

    public void AddSceneBuffer(string sceneName)
    {
        SceneBuffer.Enqueue(sceneName);
    }

    public void LoadScene(string sceneName)
    {
        if(!IsSceneMoving)
        {
            currentScene = sceneName;

            currentloading = Instantiate(loadingPrefab).GetComponent<LoadingManager>();

            StartCoroutine(LoadSceneByCoroutine(sceneName));
        }
    }

    private IEnumerator LoadSceneByCoroutine(string sceneName)
    {
        IsSceneMoving = true;

        yield return new WaitForSeconds(currentloading.FadeDuration);

        IsSceneMoving = false;

        SceneManager.LoadScene(sceneName);

        if (sceneName == Scene.Main) Destroy(gameObject);
    }

    public void ReloadScene()
    {
        LoadScene(currentScene);
    }

    public void ProcessSceneBuffer()
    {
        if (SceneBuffer.Count > 0) LoadScene(SceneBuffer.Dequeue());
        else Debug.LogError("Error : SceneBuffer is empty");
    }

    public enum PlayType
    { Default, Gallery }
}
