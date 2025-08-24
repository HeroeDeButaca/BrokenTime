using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private AudioSource bgmSource;
    private List<AudioSource> sfxSource = new List<AudioSource>();
    private const int SFX_POOL_SIZE = 5;

    [Header("Audio Clips por Escena")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        bgmSource = transform.Find("BGM_source").GetComponent<AudioSource>();

        for (int i = 0; i < SFX_POOL_SIZE; i++)
        {
            GameObject sfxObj = new GameObject("SFX_Source_" + (i + 1));
            sfxObj.isStatic = true;
            sfxObj.transform.parent = gameObject.transform;
            AudioSource src = sfxObj.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0;
            sfxSource.Add(src);
        }

        bgmSource.loop = true;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Menu")
        {
            PlayBGM(menuMusic);
        }
        else if (scene.name == "Level1") 
        {
            PlayBGM(gameMusic);
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null)
            return;

        if (bgmSource.clip == clip && bgmSource.isPlaying)
            return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        foreach (AudioSource i in sfxSource)
        {
            if (!i.isPlaying)
            {
                i.PlayOneShot(clip);
                return;
            }
        }
    }
}
