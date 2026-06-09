using UnityEngine;
using UnityEngine.UI;

public class AffectionEffectView : MonoBehaviour
{
    [SerializeField] private Sprite affectionUpImage;
    [SerializeField] private Sprite affectionDownImage;

    public void Initialize(AffectionChangeType changeType)
    {
        if (changeType == AffectionChangeType.Up)
        {
            GetComponent<Image>().sprite = affectionUpImage;
        }
        else if (changeType == AffectionChangeType.Down)
        {
            GetComponent<Image>().sprite = affectionDownImage;
        }
        else Debug.LogError("Error : Unknown AffectionChangeType");
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }

    public enum AffectionChangeType
    { Up, Down }
}
