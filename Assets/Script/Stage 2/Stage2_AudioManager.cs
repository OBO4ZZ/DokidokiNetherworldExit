using UnityEngine;

public class Stage2_AudioManager : MonoBehaviour
{
    [Header("MonoBehavior")]
    [SerializeField] private AudioSource audioSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bomb;
    [SerializeField] private AudioClip fail;
    [SerializeField] private AudioClip siren;
    [SerializeField] private AudioClip succes;

    public void PlayBomb()
    {
        audioSource.clip = bomb;
        audioSource.Play();
    }

    public void PlayFail()
    {
        audioSource.clip = fail;
        audioSource.Play();
    }

    public void PlaySiren()
    {
        audioSource.clip = siren;
        audioSource.Play();
    }

    public void PlaySucces()
    {
        audioSource.clip = succes;
        audioSource.Play();
    }
}
