using UnityEngine;
using Selection = Dialog.Selection;

public class SelectionView : MonoBehaviour
{
    [HideInInspector] public DialogManager dialogManager;

    [SerializeField] private GameObject selectionButtonPrefab;

    [SerializeField] private Vector2 defaultPosition;
    [SerializeField] private float verticalInterval;

    private SelectionButton[] selectionButtons;

    public void GenerateSelectionButton(Selection[] selections)
    {
        int intervalMultiply = 0;

        selectionButtons = new SelectionButton[selections.Length];

        foreach(Selection item in selections)
        {
            GameObject tempButton = Instantiate(selectionButtonPrefab, transform);
            
            tempButton.GetComponent<RectTransform>().anchoredPosition
                = defaultPosition + new Vector2(0, -verticalInterval * intervalMultiply);

            SelectionButton tempSelectionButton = tempButton.GetComponent<SelectionButton>();
            tempSelectionButton.AllocatedSelection = item;
            tempSelectionButton.dialogManager = dialogManager;

            intervalMultiply++;
        }
    }

    public void Destroy()
    {
        foreach(SelectionButton item in selectionButtons)
        {
            Destroy(item);
        }
        Destroy(gameObject);
    }
}
