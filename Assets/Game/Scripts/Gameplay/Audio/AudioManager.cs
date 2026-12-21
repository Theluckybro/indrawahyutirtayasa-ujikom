using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _sfxSource;

    public static AudioManager Instance { get; private set; }

    public void PlayBgm(AudioClip clip)
    {
        bool isSameClip = _bgmSource.clip == clip && _bgmSource.isPlaying;
        if (isSameClip)
        {
            return;
        }

        _bgmSource.clip = clip;
        _bgmSource.loop = true;
        _bgmSource.Play();
    }

    public void PlaySfx(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }
        _sfxSource.PlayOneShot(clip);
    }

    private void Awake()
    {
        bool hasInstance = Instance != null && Instance != this;
        if (hasInstance)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
