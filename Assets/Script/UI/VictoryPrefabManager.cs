using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class VictoryPrefabManager : MonoBehaviour
{
    [SerializeField] private Image backGround;

    public SceneFlowManager SceneFlowManager { private get; set; }

    private void Awake()
    {
        Color tempColor = Color.white;
        tempColor.a = 0;

        backGround.color = tempColor;
        
        backGround.DOFade(1, 0.5f);
    }

    public void Move()
    {
        SceneFlowManager.Move();
    }
}
