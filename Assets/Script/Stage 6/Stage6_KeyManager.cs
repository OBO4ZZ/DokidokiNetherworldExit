using UnityEngine;

[CreateAssetMenu(fileName = "Stage6_KeyManager", menuName = "Scriptable Objects/Stage6_KeyManager")]
public class Stage6_KeyManager : ScriptableObject
{
    [SerializeField] private KeyCode leftKey;
    [SerializeField] private KeyCode rightKey;
    [SerializeField] private KeyCode downKey;
    [SerializeField] private KeyCode upKey;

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

    public KeyCode UpKey
    {
        get { return upKey; }
        set { upKey = value; }
    }
}
