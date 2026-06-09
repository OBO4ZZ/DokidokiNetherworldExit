using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
	public AudioMixer mixer;
	[SerializeField] private AudioSource buttonSfx;

	public void ClickSfx()
	{
		buttonSfx.Play();
	}
	public void SetMaster(float Vol)
	{
		mixer.SetFloat("Master", Mathf.Log10(Vol) * 20);
	}
	public void SetBgm(float Vol)
	{
		mixer.SetFloat("Bgm", Mathf.Log10(Vol) * 20);
	}
	public void SetSfx(float Vol)
	{
		mixer.SetFloat("Sfx", Mathf.Log10(Vol) * 20);
	}
}
