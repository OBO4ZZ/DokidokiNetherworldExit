using System.Collections.Generic;
using DG.Tweening;
using NUnit.Framework;
using UnityEngine;

public class Stage6_HealthManager : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject healthBar;

    [Header("MonoBehavior")]
    [SerializeField] private Canvas canvas;

    [Header("Position")]
    [SerializeField] private Vector2 defaultPosition;
    [SerializeField] private float positionIncrement;

    [Header("Animation Setting")]
    [SerializeField] private float animationDuration;
    [SerializeField] private float maxScale;

    private List<GameObject> healthBarList;

    public void SetHealth(int currentHealth)
    {
        if(healthBarList == null) healthBarList = new List<GameObject>();
        
        while (currentHealth > healthBarList.Count)
        {
            healthBarList.Add(Instantiate(healthBar, canvas.transform));

            healthBarList[^1].transform.localScale = Vector3.zero;
            healthBarList[^1].transform.DOScale(Vector3.one * maxScale, animationDuration);

            healthBarList[^1].GetComponent<RectTransform>().anchoredPosition = new Vector2(
                defaultPosition.x + positionIncrement * (healthBarList.Count-1), 
                defaultPosition.y
            );
        }
        while(currentHealth < healthBarList.Count)
        {
            healthBarList[^1].transform.DOKill();
            healthBarList[^1].transform.DOScale(Vector3.zero, animationDuration);
            
            healthBarList.RemoveAt(healthBarList.Count-1);
        }
    }
}