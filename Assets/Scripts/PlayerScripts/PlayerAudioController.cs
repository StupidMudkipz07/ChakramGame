using System.Collections.Generic;
using UnityEngine;

public class PlayerAudioController : MonoBehaviour
{
    [SerializeField] List<AudioClip> sounds;

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(int soundsNumber)
    {
        audioSource.PlayOneShot(sounds[soundsNumber]);
    }

    public void PlaySoundWhenReady(int soundsNumber)
    {
        if (audioSource.isPlaying)
        {
            return;
        }

        audioSource.PlayOneShot(sounds[soundsNumber]);
    }
}
