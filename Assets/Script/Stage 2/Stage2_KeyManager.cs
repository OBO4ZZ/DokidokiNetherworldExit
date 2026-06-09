using UnityEngine;

[CreateAssetMenu(fileName = "Stage2_KeyManager", menuName = "Scriptable Objects/Stage2_KeyManager")]
public class Stage2_KeyManager : ScriptableObject
{
    [SerializeField] private KeyCode leftKey;
    [SerializeField] private KeyCode rightKey;
    [SerializeField] private KeyCode downKey;

    [SerializeField] private KeyCode settingKey;

    public KeyCode LeftKey
    {
        get { return leftKey; }
        set { leftKey = value; }
    }

    public KeyCode RightKey
    {
        get { return rightKey; }
        set { rightKey = value; }
    }

    public KeyCode DownKey
    {
        get { return downKey; }
        set { downKey = value; }
    }

    public KeyCode SettingKey
    {
        get { return settingKey; }
    }
}
