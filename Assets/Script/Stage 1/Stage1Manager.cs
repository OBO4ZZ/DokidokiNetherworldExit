using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Stage1Manager : MonoBehaviour
{
	[SerializeField] private int bpm;
	[SerializeField] private int level;
	[SerializeField] private int[] accuracyCount = {0, 0, 0, 0};
	[SerializeField] private double currentTime = 0d;
	[SerializeField] private float[] levelAccurcy = new float[3];

	[SerializeField] private GameObject[] note = new GameObject[6];
    [SerializeField] private GameObject pos;
	[SerializeField] private GameObject nowNote;
	[SerializeField] private GameObject[] accuracyOj = new GameObject[3];
	[SerializeField] private AudioSource song;
	[SerializeField] private RhythmChart Chart;

	[SerializeField] private DifficultyManager difficultyManager;
	[SerializeField] private SceneFlowManager sceneFlowManager;
	[SerializeField] private EffectManager effectManager;

	private float accuracy;
	private float beatInterval;
	private bool gameEnd = false;

	private bool songPlay = false;
	private int noteCount = 0;

	private void Awake()
	{
		switch (difficultyManager.Stage7)
		{

			case DifficultyManager.Difficulty.Easy:
				level = 0;
				break;
			case DifficultyManager.Difficulty.Normal:
				level = 1;
				break;
			case DifficultyManager.Difficulty.Hard:
				level = 2;
				break;
			default:
				level = 1;
				break;
		}
		beatInterval = 60f / bpm;
		GameObject startNote = Instantiate(note[5]);
	}
	private void Update()
	{
		if (!song.isPlaying)
		{
			if(nowNote != null)
			{
				if (nowNote.transform.position.x <= -6.75)
				{
					song.Play();
					songPlay = true;
				}
			}
			else if(!gameEnd && songPlay && noteCount >= Chart.Chart.Length)
			{
				gameEnd = true;
				GameJudgment();
			}
			
		}
		else if (song.isPlaying)
		{
			currentTime += Time.deltaTime;

			if (Chart.Chart.Length > noteCount && currentTime >= (Chart.Chart[noteCount].Time) * beatInterval)
			{

				switch (Chart.Chart[noteCount].key)
				{
					case KeyCode.Space:
						Instantiate(note[0]);
						break;
					case KeyCode.UpArrow:
						Instantiate(note[1]);
						break;
					case KeyCode.RightArrow:
						Instantiate(note[2]);
						break;
					case KeyCode.DownArrow:
						Instantiate(note[3]);
						break;
					case KeyCode.LeftArrow:
						Instantiate(note[4]);
						break;
					default:
						Instantiate(note[0]);
						break;
				}

				noteCount++;
			}
		}

		if (nowNote != null)
		{
			if (!gameEnd)
			{
				if (Input.GetKeyDown(nowNote.GetComponent<NoteManager>().noteKey) && noteCount != 0)
				{
					pos.transform.position = nowNote.transform.position;
					noteAccuracy(nowNote.transform.position);
					Destroy(nowNote);
				}
			}
				
		}
			
		
	}
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (nowNote == null)
		{
			nowNote = collision.gameObject;
		}
		
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		float distance = Mathf.Abs(this.transform.position.x - collision.gameObject.transform.position.x);
		if (accuracyOj[2].transform.localScale.x / 2 < distance && noteCount != 0)
		{
			ShowAccuracy(3);
		}
		Destroy(collision.gameObject);
		nowNote = null;
	}

	private void noteAccuracy(Vector3 notePos)
	{
		float distance = Mathf.Abs(this.transform.position.x -notePos.x);
		if(accuracyOj[0].transform.localScale.x / 2 >= distance)
		{
			ShowAccuracy(0);
		}
		else if (accuracyOj[1].transform.localScale.x / 2 >= distance)
		{
			ShowAccuracy(1);
		}
		else if (accuracyOj[2].transform.localScale.x / 2 >= distance)
		{
			ShowAccuracy(2);
		}
		else 
		{
			ShowAccuracy(3);
		}

	}//판정
	private void ShowAccuracy(int i)
	{
		accuracyCount[i]++;
		effectManager.JudgeementEffect(i);
		
	}//판정 표시
	private void GameJudgment()
	{
		
		accuracy += accuracyCount[0] * 1f;
		accuracy += accuracyCount[1] * 0.75f;
		accuracy += accuracyCount[2] * 0.5f;
		print(accuracy);

		accuracy = (accuracy / Chart.Chart.Length) * 100; 
		print(accuracy);

		if(accuracy >= levelAccurcy[level])
		{
			Victory();
		}
		else Defeat();

	}
	public void Victory()
	{
		sceneFlowManager.OnVictory();
	}
	private void Defeat()
	{
		sceneFlowManager.OnDefeat();
	}


}
