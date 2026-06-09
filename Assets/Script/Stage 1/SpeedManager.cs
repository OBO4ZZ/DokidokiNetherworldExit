using JetBrains.Annotations;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpeedManager : MonoBehaviour
{
	public float noteSpeed;

	[SerializeField] private Text noteText;
	[SerializeField] private int bpm;
	[SerializeField] private GameObject note;
	[SerializeField] private GameObject pos;
	[SerializeField] private GameObject nowNote;
	[SerializeField] private GameObject[] accuracyOj = new GameObject[3];
	[SerializeField] private RhythmChart Chart;

	[SerializeField]private EffectManager effectManager;

	private float beatInterval;
	private double currentTime = 0d;


	private void Awake()
	{
		Chart.NoteSpeed = noteSpeed;
		noteText.text = noteSpeed.ToString("F1");
		beatInterval = 60f / bpm;
	}
	private void Update()
	{
		currentTime += Time.deltaTime;
		if (currentTime >= 1 * beatInterval)
		{
			Instantiate(note);
			currentTime -= 1 * beatInterval;
		}
		

		if (nowNote != null)
		{
				if (Input.anyKeyDown)
				{
					pos.transform.position = nowNote.transform.position;
					noteAccuracy(nowNote.transform.position);
					Destroy(nowNote);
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
		if (accuracyOj[2].transform.localScale.x / 2 < distance)
		{
			ShowAccuracy(3);
		}
		Destroy(collision.gameObject);
		nowNote = null;
	}

	private void noteAccuracy(Vector3 notePos)
	{
		float distance = Mathf.Abs(this.transform.position.x - notePos.x);
		if (accuracyOj[0].transform.localScale.x / 2 >= distance)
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

	}
	private void ShowAccuracy(int i)
	{
		effectManager.JudgeementEffect(i);
	}
	public void Sttage1Start()
	{
		Chart.NoteSpeed = noteSpeed;
		SceneManager.LoadScene("Stage1Scene");
	}
	public void noteSpeedP()
	{
		noteSpeed += 0.5f;
		Chart.NoteSpeed = noteSpeed;
		noteText.text = noteSpeed.ToString("F1");
	}
	public void noteSpeedM()
	{
		noteSpeed -= 0.5f;
		Chart.NoteSpeed = noteSpeed;
		noteText.text = noteSpeed.ToString("F1");
	}


}
