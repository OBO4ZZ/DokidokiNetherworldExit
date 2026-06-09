using UnityEngine;

public class OptionManager : MonoBehaviour
{
    [Header("MonoBehavior")]
    [SerializeField] private Canvas canvas;

    [Header("Prefabs")]
    [SerializeField] private GameObject optionViewPrefab;

    private GameObject currentOptionView;

    public void OpenOptionView()
    {
        if (currentOptionView == null)
        {
            DialogManager.isAllowClick = false;
            currentOptionView = Instantiate(optionViewPrefab, canvas.transform);
            currentOptionView.GetComponent<OptionView>().canvas = canvas;
        }
    }
}
