using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Selection = Dialog.Selection;

public class SelectionButton : MonoBehaviour
{
    [HideInInspector] public DialogManager dialogManager;

    [SerializeField] private TextMeshProUGUI buttonText;

    private Selection allocatedSelection;

    public Selection AllocatedSelection
    {
        get => allocatedSelection;
        set
        {
            allocatedSelection = value;
            buttonText.text = allocatedSelection.Line;
        }
    }

    public void OnClick()
    {
        dialogManager.OnSelection(AllocatedSelection);
    }
}
