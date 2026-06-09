using UnityEngine;

[CreateAssetMenu(fileName = "Stage3_KeyManager", menuName = "Scriptable Objects/Stage3_KeyManager")]
public class Stage3_KeyManager : ScriptableObject
{
    [SerializeField] private KeyCode upKey;
    [SerializeField] private KeyCode downKey;

    public KeyCode UpKey
    {
        get
        {
            return upKey;
        }
        set
        {
            upKey = value;
        }
    }

    public KeyCode DownKey
    {
        get
        {
            return downKey;
        }
        set
        {
            downKey = value;
        }
    }
}
