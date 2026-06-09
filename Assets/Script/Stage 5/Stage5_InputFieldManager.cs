using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public class Stage5_InputFieldManager : MonoBehaviour
{
    [SerializeField] private Text text;
    
    public Stage5_Manager Manager
    { private get; set; }

    [SerializeField] private InputField inputField;
    private void Awake()
    {
        inputField = GetComponent<InputField>();
    }

    private void Update()
    {
        inputField.ActivateInputField();
    }

    public void OnSubmit(string currentInput)
    {
        Manager.OnSumbit(currentInput);
    }

    public Text InputText => text;
}
