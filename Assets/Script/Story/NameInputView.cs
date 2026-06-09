using UnityEngine;

public class NameInputView : MonoBehaviour
{
    public DialogManager dialogManager;

    public void OnSubmit(string name)
    {
        dialogManager.OnSubmitName(name);
    }
}
