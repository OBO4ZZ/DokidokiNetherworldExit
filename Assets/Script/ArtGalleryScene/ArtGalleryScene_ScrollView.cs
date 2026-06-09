using UnityEngine;

public class ArtGalleryScene_ScrollView : MonoBehaviour
{
    public static bool IsAllowScroll = true;

    [Header("Scroll Range")]
    [SerializeField] private float maxScrollRate;
    [SerializeField] private float minScrollRate;

    [Header("Scroll Sensitivity")]
    [SerializeField] private float Sensitivity;

    private float toPos;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        toPos = rectTransform.anchoredPosition.y;
    }

    private void Update()
    {
        HandleScroll();
    }

    private void HandleScroll()
    {
        if (!IsAllowScroll)
            return;

        float scrollRate = -Input.GetAxis("Mouse ScrollWheel");

        scrollRate *= Sensitivity;

        if (toPos + scrollRate > maxScrollRate || toPos + scrollRate < minScrollRate)
            return;

        toPos += scrollRate;

        rectTransform.anchoredPosition = Vector3.Lerp(
            rectTransform.anchoredPosition,
            new Vector2(rectTransform.anchoredPosition.x, toPos),
            Time.deltaTime * 10
        );
    }
}