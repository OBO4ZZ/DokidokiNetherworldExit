using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class Stage4Manager : MonoBehaviour
{
	public float Speed = 10f;
	public AudioSource CarSfx;
	public bool GameEnd = false;

	[SerializeField] private int carDataNum;
	[SerializeField] private float timer;
	[SerializeField] private float timeLimit;

	[SerializeField] private Stage4_SortingData[] eazyCarData;
	[SerializeField] private Stage4_SortingData[] normalCarData;
	[SerializeField] private Stage4_SortingData[] hardCarData;

	[SerializeField] private SceneFlowManager sceneFlowManager;

	[SerializeField]private DifficultyManager difficultyManager;

	[SerializeField] private Slider timerSlider;

	[SerializeField] private AudioSource clearSfx;
	[SerializeField] private AudioSource resetSfx;


	private int level;
	private int random;
	private GameObject[] car;


	private void Awake()
	{
		timer = Time.time;
		timerSlider.maxValue = timeLimit;
		timerSlider.value = timeLimit;

		Deployment();
	}


	private void Deployment()
	{
		switch (difficultyManager.Stage4)
		{

			case DifficultyManager.Difficulty.Easy:
				random = Random.Range(0, eazyCarData.Length);
				car = new GameObject[eazyCarData[random].CarPos.Length];

				for (int i = 0; i < eazyCarData[random].CarPos.Length; i++)
				{
					car[i] = Instantiate(eazyCarData[random].CarPrefab[i], eazyCarData[random].CarPos[i], Quaternion.identity);

				}
				level = 1;
				break;
			case DifficultyManager.Difficulty.Normal:
				random = Random.Range(0, normalCarData.Length);
				car = new GameObject[normalCarData[random].CarPos.Length];

				for (int i = 0; i < normalCarData[random].CarPos.Length; i++)
				{
					car[i] = Instantiate(normalCarData[random].CarPrefab[i], normalCarData[random].CarPos[i], Quaternion.identity);
				}
				level = 2;
				break;
			case DifficultyManager.Difficulty.Hard:
				random = Random.Range(0, hardCarData.Length);
				car = new GameObject[hardCarData[random].CarPos.Length];

				for (int i = 0; i < hardCarData[random].CarPos.Length; i++)
				{
					car[i] = Instantiate(hardCarData[random].CarPrefab[i], hardCarData[random].CarPos[i], Quaternion.identity);
				}
				level = 3;
				break;
			default:

				random = Random.Range(0, normalCarData.Length);
				car = new GameObject[normalCarData[random].CarPos.Length];

				for (int i = 0; i < normalCarData[random].CarPos.Length; i++)
				{
					car[i] = Instantiate(normalCarData[random].CarPrefab[i], normalCarData[random].CarPos[i], Quaternion.identity);
				}
				level = 2;
				break;
		}
	}
	void Update()
	{
		if (!GameEnd)
		{
			timerSlider.value = timeLimit - (Time.time - timer);
			if (timerSlider.value <= 0)
			{
				Defeat();
				GameEnd = true;
			}
		}
	}

	public void Reset()
	{
		if(!GameEnd)
		{
			resetSfx.Play();
			for (int i = 0; i < car.Length; i++)
			{
				Destroy(car[i]);
			}
			switch (level)
			{
				case 1:
					for (int i = 0; i < eazyCarData[random].CarPos.Length; i++)
					{
						car[i] = Instantiate(eazyCarData[random].CarPrefab[i], eazyCarData[random].CarPos[i], Quaternion.identity);
					}
					break;
				case 2:
					for (int i = 0; i < normalCarData[random].CarPos.Length; i++)
					{
						car[i] = Instantiate(normalCarData[random].CarPrefab[i], normalCarData[random].CarPos[i], Quaternion.identity);
					}
					break;
				case 3:
					for (int i = 0; i < hardCarData[random].CarPos.Length; i++)
					{
						car[i] = Instantiate(hardCarData[random].CarPrefab[i], hardCarData[random].CarPos[i], Quaternion.identity);
					}
					break;
				default:
					for (int i = 0; i < normalCarData[random].CarPos.Length; i++)
					{
						car[i] = Instantiate(normalCarData[random].CarPrefab[i], normalCarData[random].CarPos[i], Quaternion.identity);
					}
					break;
			}
		}
		
	}
	public void Victory()
	{
		clearSfx.Play();
		sceneFlowManager.OnVictory();
	}
	private void Defeat()
	{
		sceneFlowManager.OnDefeat();
	}
}
