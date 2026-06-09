using UnityEngine;
using UnityEngine.UI;

public class SkipView : MonoBehaviour
{
    [Header("MonoBehaavior")]
    [SerializeField] private Image noneSkipButtonImage;
    [SerializeField] private Image slowSkipButtonImage;
    [SerializeField] private Image fastSkipButtonImage;

    [Header("Color Settings")]
    [SerializeField] private Color unPressedColor;
    [SerializeField] private Color pressedColor;

    private void Awake()
    {
        noneSkipButtonImage.color = pressedColor;
        slowSkipButtonImage.color = unPressedColor;
        fastSkipButtonImage.color = unPressedColor;
    }

    public void SyncColorByPressed(Image button)
    {
        noneSkipButtonImage.color = unPressedColor;
        slowSkipButtonImage.color = unPressedColor;
        fastSkipButtonImage.color = unPressedColor;

        button.color = pressedColor;
    }
}
