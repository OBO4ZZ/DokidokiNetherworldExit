using UnityEngine;

public class GameGalleryScene_ModeChooser : MonoBehaviour
{
    public void OnlyGame()
    {
        Scene.Controller.playType = SceneController.PlayType.Gallery;
    }

    public void WithStory()
    {
        Scene.Controller.playType = SceneController.PlayType.Default;
    }
}
