using System.Threading;
using System;
using UnityEngine;
using UnityEngine.UI;

public class ChartCreateScript : MonoBehaviour
{
	[SerializeField] private AudioSource song;
	[SerializeField] private RhythmChart Chart;
	[SerializeField] private float currentTime = 0;
	[SerializeField] private Image image;
	[SerializeField] private EffectManager effectManager;
	private int Count = 0;

	void Awake()
	{
		/*
		for (int i = 0; i < Chart.Chart.Length; i++)
		{
			Chart.Chart[i].Time += 1;
		}*/
		//song.Play();
		//O();

	}

	void Update()
	{
		
		currentTime += Time.deltaTime;
		if(!song.isPlaying)
		{
			Array.Resize(ref Chart.Chart, Count + 1);

		}
		if (Input.anyKeyDown)
		{
			Chart.Chart[Count++].Time = currentTime;
		}
		
	}
	private void O()
	{

		for (int i = 0; i < Chart.Chart.Length; i++)
		{
			Chart.Chart[i].Time = Chart.Chart[i].Time / (60f / 123);
			Chart.Chart[i].Time = Mathf.Round(Chart.Chart[i].Time * 4) / 4f;

			Chart.Chart[i].key = KeyCode.Space;
		}
	}
}
	
