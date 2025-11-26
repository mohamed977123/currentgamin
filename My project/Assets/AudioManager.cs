using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioSource musicSource;
    public AudioSource  sfxSource;
    public AudioClip overWorldMusic;
    public AudioClip caveMusic;
    public AudioClip[] variousSFX;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }else Destroy(gameObject);
    }
    void Start()
    {
        musicSource.clip = overWorldMusic;
        musicSource.Play();
    }
    public void playMusicSFX(AudioClip clip)
    {
        sfxSource.clip = clip;
        sfxSource.Play();
    }
    public void playMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }
    public void playRandomSFX(params AudioClip[] clips)
    {
        variousSFX = clips;
        int index = Random.Range(0,variousSFX.Length);
        sfxSource.PlayOneShot(variousSFX[index]);
    }

    void Update()
    {
        
    }
}
