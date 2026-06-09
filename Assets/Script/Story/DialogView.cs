using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogView : MonoBehaviour
{
    public TextMeshProUGUI Name;
    
    [HideInInspector] public TextMeshProUGUI Line;

    [SerializeField] private TextMeshProUGUI MiddleLine;
    [SerializeField] private TextMeshProUGUI DefaultLine;
    [SerializeField] private Image DottedLine;

    private void Awake()
    {
        Line = null;
    }

    public void SetMiddleLine()
    {
        Destroy(DefaultLine.gameObject);
        Destroy(DottedLine.gameObject);
        Line = MiddleLine;
    }

    public void SetDefaultLine()
    {
        Destroy(MiddleLine.gameObject);
        Line = DefaultLine;
    }

    public void HideName()
    {
        if(Name != null) Destroy(Name.gameObject);
    }
}
