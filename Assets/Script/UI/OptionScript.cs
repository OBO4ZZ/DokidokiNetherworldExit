using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class OptionScript : MonoBehaviour
{
	[SerializeField]private AudioMixer mixer;
	public Slider master;
	public Slider bgm;
	public Slider sfx;

	public void Awake()
	{
		float m;
		mixer.GetFloat("Master", out m);
		master.value = Mathf.Pow(10, m / 20);

		float b;
		mixer.GetFloat("Bgm", out b);
		bgm.value = Mathf.Pow(10, b / 20);

		float s;
		mixer.GetFloat("Sfx", out s);
		sfx.value = Mathf.Pow(10, s / 20);

	}
	public void OptionClose()
	{
		Destroy(this.gameObject);
	}
	public void FullScreenOn()
	{
		Screen.fullScreen = true;
	}
	public void FullScreenOff()
	{
		Screen.fullScreen = false;
	}
}
