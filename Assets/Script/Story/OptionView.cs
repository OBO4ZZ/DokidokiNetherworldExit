using UnityEngine;

public class OptionView : MonoBehaviour
{
    [HideInInspector] public Canvas canvas;

    [Header("Prefabs")]
    [SerializeField] private GameObject optionPrefab;
    [SerializeField] private GameObject exitPrefab;
    [SerializeField] private GameObject mainExitPrefab;
    [SerializeField] private GameObject startMenuPrefab;

    [Header("Scale Setting")]
    [SerializeField] private float defaultScaleMultiply;

    private GameObject currentView;


    private GameObject currentStartMenu;

    public void Destroy()
    {
        DialogManager.isAllowClick = true;
        
        Destroy(gameObject);
    }

    public void Save()
    {

    }

    public void Load()
    {
        if(currentStartMenu == null) currentStartMenu = Instantiate(startMenuPrefab, canvas.transform);
    }

    public void Setting()
    {
        if(currentView != null) Destroy(currentView);
        currentView = Instantiate(optionPrefab, canvas.transform);
        SetView();
    }

    public void Power()
    {
        if (currentView != null) Destroy(currentView);
        currentView = Instantiate(exitPrefab, canvas.transform);
        SetView();
    }

    public void Quit()
    {
        if (currentView != null) Destroy(currentView);
        currentView = Instantiate(mainExitPrefab, canvas.transform);
        SetView();
    }

    private void SetView()
    {
        currentView.transform.localScale *= defaultScaleMultiply;
    }
}
