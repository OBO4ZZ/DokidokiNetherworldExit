using UnityEngine;

public class Skiper : MonoBehaviour
{
    private void Awake()
    {
        Scene.Controller.LoadScene(Scene.Main);
    }
}
