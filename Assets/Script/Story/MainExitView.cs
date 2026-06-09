using UnityEngine;

public class MainExitView : MonoBehaviour
{
    public void Yes()
    {
        Scene.Controller.LoadScene(Scene.Main);
    }

    public void No()
    {
        Destroy(gameObject);
    }
}
