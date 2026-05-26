using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class SfxManager : MonoBehaviour
{
    public static SfxManager Instance { get; private set; }

    [Header("音效资源（在 Inspector 里绑定）")]
    [SerializeField] private AudioClip catchAppleClip;
    [SerializeField] private AudioClip missAppleClip;
    [SerializeField] private AudioClip gameOverClip;

    [Header("播放设置")]
    [SerializeField] private float defaultVolume = 1f;

    private const string SfxVolumeKey = "SfxMasterVolume";
    private const string SfxMuteKey = "SfxMuted";

    private AudioSource audioSource;
    private float masterVolume = 1f;
    private bool isMuted;
    private bool loggedMissingClipWarning;

    public float MasterVolume => masterVolume;
    public bool IsMuted => isMuted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Instance.MergeMissingClipsFrom(this);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;

        SceneManager.sceneLoaded += OnSceneLoaded;
        LoadSettings();
    }

    private void MergeMissingClipsFrom(SfxManager other)
    {
        if (other == null) return;

        if (catchAppleClip == null && other.catchAppleClip != null)
        {
            catchAppleClip = other.catchAppleClip;
        }

        if (missAppleClip == null && other.missAppleClip != null)
        {
            missAppleClip = other.missAppleClip;
        }

        if (gameOverClip == null && other.gameOverClip != null)
        {
            gameOverClip = other.gameOverClip;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    public static SfxManager EnsureInstance()
    {
        if (Instance != null)
        {
            return Instance;
        }

        GameObject go = new GameObject("SfxManager");
        return go.AddComponent<SfxManager>();
    }

    public void PlayCatchApple()
    {
        catchAppleClip = ResolveClip(
            catchAppleClip,
            "catch", "caught", "success", "hit",
            "接到", "接住", "苹果"
        );
        PlayClip(catchAppleClip, "接到苹果");
    }

    public void PlayMissApple()
    {
        missAppleClip = ResolveClip(
            missAppleClip,
            "miss", "fail", "drop", "lose",
            "没接到", "漏接", "掉落"
        );
        PlayClip(missAppleClip, "没接到苹果");
    }

    public void PlayGameOver()
    {
        gameOverClip = ResolveClip(
            gameOverClip,
            "gameover", "game_over", "over", "end",
            "游戏结束", "结束"
        );
        PlayClip(gameOverClip, "游戏结束");
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, masterVolume);
        PlayerPrefs.Save();
        ApplyGlobalVolume();
    }

    public void SetMuted(bool muted)
    {
        isMuted = muted;
        PlayerPrefs.SetInt(SfxMuteKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyGlobalVolume();
    }

    public void ToggleMute()
    {
        SetMuted(!isMuted);
    }

    private void PlayClip(AudioClip clip, string eventName)
    {
        if (clip == null)
        {
            if (!loggedMissingClipWarning)
            {
                loggedMissingClipWarning = true;
                Debug.LogWarning("SfxManager: 未找到音效资源。请在 Inspector 绑定音频，或将音频文件名包含 catch/miss/gameover 等关键词。");
            }
            return;
        }

        if (audioSource == null || isMuted)
        {
            return;
        }

        float finalVolume = Mathf.Clamp01(masterVolume) * Mathf.Clamp01(defaultVolume);
        if (finalVolume <= 0f)
        {
            return;
        }

        audioSource.PlayOneShot(clip, finalVolume);
    }

    private static AudioClip ResolveClip(AudioClip current, params string[] hints)
    {
        if (current != null)
        {
            return current;
        }

        AudioClip[] allClips = Resources.FindObjectsOfTypeAll<AudioClip>();
        if (allClips == null || allClips.Length == 0)
        {
            return null;
        }

        for (int i = 0; i < allClips.Length; i++)
        {
            AudioClip clip = allClips[i];
            if (clip == null || string.IsNullOrWhiteSpace(clip.name))
            {
                continue;
            }

            string clipName = clip.name.ToLowerInvariant();
            for (int j = 0; j < hints.Length; j++)
            {
                string hint = hints[j];
                if (string.IsNullOrWhiteSpace(hint))
                {
                    continue;
                }

                string loweredHint = hint.ToLowerInvariant();
                if (clipName.Contains(loweredHint))
                {
                    return clip;
                }
            }
        }

        return null;
    }

    private void LoadSettings()
    {
        masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, defaultVolume));
        isMuted = PlayerPrefs.GetInt(SfxMuteKey, 0) == 1;
        ApplyGlobalVolume();
    }

    private void ApplyGlobalVolume()
    {
        float finalVolume = isMuted ? 0f : masterVolume;
        AudioListener.volume = finalVolume;

        // 强制同步场景中所有 AudioSource，确保 BGM 也受滑杆控制。
        AudioSource[] allSources = FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < allSources.Length; i++)
        {
            AudioSource source = allSources[i];
            if (source == null) continue;
            source.volume = finalVolume;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyGlobalVolume();
    }
}
