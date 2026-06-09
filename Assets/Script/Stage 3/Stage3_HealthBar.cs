using UnityEngine;
using UnityEngine.UI;

public class Stage3_HealthBar : MonoBehaviour
{
    [HideInInspector] public Transform target;

    [Header("MonoBehavior")]
    [SerializeField] Slider slider;
    [SerializeField] RectTransform rectTransform;

    [Header("Position Setting")]
    [SerializeField] Vector2 defaultHealthBarPosition;

    private const float lerpSpeed = 0.1f;
    
    private float currentRatio;
    
    void Update()
    {
        if (target == null) return;

        rectTransform.position = target.position + new Vector3(defaultHealthBarPosition.x, defaultHealthBarPosition.y, 0);

        slider.value = slider.value * (1-lerpSpeed) + (slider.value + currentRatio) / 2 * lerpSpeed;
    }

    public void SetHealth(float healthCapacity, float currentHealth)
    {
        currentRatio = currentHealth / healthCapacity;
    }
}
