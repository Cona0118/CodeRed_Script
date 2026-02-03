using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    public AudioSource sfxSource;
    public AudioSource sfxSourceWalk;
    public AudioSource sfxSourceSpray;
    public AudioSource bgmSource;

    private float sfxVolume = 1f;
    private float bgmVolume = 1f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // SFX 전용
            sfxSource = gameObject.AddComponent<AudioSource>();

            sfxSourceWalk = gameObject.AddComponent<AudioSource>();
            sfxSourceWalk.loop = true;

            sfxSourceSpray = gameObject.AddComponent<AudioSource>();
            sfxSourceSpray.loop = true;

            // BGM 전용
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true; // 배경음은 반복 재생

            LoadVolume();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = value;
        sfxSource.volume = sfxVolume;
        sfxSourceWalk.volume = sfxVolume;
        sfxSourceSpray.volume = sfxVolume;
    }

    public void SetBGMVolume(float value)
    {
        bgmVolume = value;
        bgmSource.volume = bgmVolume;
    }

    public void LoadVolume()
    {
        float savedValue = PlayerPrefs.GetFloat("SFXVolume", 100f);
        sfxVolume = savedValue / 100f;

        savedValue = PlayerPrefs.GetFloat("BGMVolume", 100f);
        bgmVolume = savedValue / 100f;

        // 실시간 볼륨 반영
        sfxSource.volume = sfxVolume;
        sfxSourceWalk.volume = sfxVolume;
        sfxSourceSpray.volume = sfxVolume;

        bgmSource.volume = bgmVolume;
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlaySFXWalk(AudioClip clip)
    {
        sfxSourceWalk.clip = clip;
        sfxSourceWalk.Play();
    }

    public void PlaySFXSpray(AudioClip clip)
    {
        sfxSourceSpray.clip = clip;
        sfxSourceSpray.Play();
    }

    public void StopSFXWalk()
    {
        sfxSourceWalk.Stop();
    }

    public void StopSFXSpray()
    {
        sfxSourceSpray.Stop();
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip != null)
        {
            if (bgmSource.clip == clip && bgmSource.isPlaying) return; // 같은 곡이면 무시
            bgmSource.clip = clip;
            bgmSource.volume = bgmVolume;
            bgmSource.Play();
        }
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }
}
