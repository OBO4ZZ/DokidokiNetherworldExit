using UnityEngine;
using static ProgressData;

public class MainScene_PlayTypeSelectView : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] private ProgressData prograssData;

	[HideInInspector] public MainScene_StartButton StartButton;

    public void OnClickDefault()
    {
        prograssData.CurrentPlayType = PlayType.Default;
        Play();
    }

    public void OnClickHard()
    {
        prograssData.CurrentPlayType = PlayType.Hard;
        Play();
    }
	public void OnDestory()
	{
		Destroy(this.gameObject);
	}
	private void Play()
    {
        StartButton.Play();
    }
}
