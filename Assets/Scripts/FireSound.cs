using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class FireSound : MonoBehaviour
{
    public static FireSound instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        instance = this;
    }

    public void PlaySFX(AudioClip audioClip, float volume = 1f)
    {
        StartCoroutine(PlaySFXCoroutine(audioClip, volume));
    }
    IEnumerator PlaySFXCoroutine(AudioClip audioClip, float volume = 1f)
    {
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.Play();

        yield return new WaitForSeconds(audioClip.length);

        Destroy(audioSource);
    }
}
