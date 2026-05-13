using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AudioSourceData {
    public AudioSource audioSource; // AudioSource
    public SoundEffectData currentSoundData; // 現在のデータ
}
public class SoundManager : MonoBehaviour
{
    private static SoundManager instance;
    public static SoundManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Object.FindAnyObjectByType<SoundManager>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("SoundManager");
                    instance = obj.AddComponent<SoundManager>();
                }
            }
            return instance;
        }

    }
    public AudioSourceData backgroundMusicSource; // 背景音楽用のAudioSource
    public int sePoolSize = 10;
    private List<AudioSourceData> seAudioSources;
    public AudioSourceData voiceSource; // 音声用のAudioSource

    public SoundEffectData makiVoiceSoundData; // まきの声の効果音データ
    public SoundEffectData saeVoiceSoundData; // さえの声の効果音データ
    static public float seVolumeFactor = 0.8f; // 効果音の音量
    static public float voiceVolumeFactor = 0.8f; // 音声の音量
    static public float backgroundMusicVolumeFactor = 0.8f; // 背景音楽の音量
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        DontDestroyOnLoad(gameObject);
        InitSEPool();
    }


    private void InitSEPool()
    {
        seAudioSources = new List<AudioSourceData>();
        for (int i = 0; i < sePoolSize; i++)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            seAudioSources.Add(new AudioSourceData { audioSource = source });
        }
    }
    public float GetSEVolumeFactor()
    {
        return seVolumeFactor;
    }
    public float SetSEVolumeFactor(float value)
    {
        seVolumeFactor = value;
        foreach (var source in seAudioSources)
        {
            if (source != null && source.audioSource != null && source.currentSoundData != null)
                source.audioSource.volume = value * source.currentSoundData.volume;
        }
        SetVoiceVolumeFactor(value);
        return seVolumeFactor;
    }
    public float GetVoiceVolumeFactor()
    {
        return voiceVolumeFactor;
    }
    public float SetVoiceVolumeFactor(float value)
    {
        voiceVolumeFactor = value;
        if (voiceSource != null && voiceSource.audioSource != null)
        {
            voiceSource.audioSource.volume = value * voiceSource.currentSoundData.volume;
        }
        return voiceVolumeFactor;
    }
    public float GetBackgroundMusicVolumeFactor()
    {
        return backgroundMusicVolumeFactor;
    }
    public float SetBackgroundMusicVolumeFactor(float value)
    {
        backgroundMusicVolumeFactor = value;
        if (backgroundMusicSource != null && backgroundMusicSource.audioSource != null)
        {
            if (backgroundMusicSource.currentSoundData != null)
                backgroundMusicSource.audioSource.volume = value * backgroundMusicSource.currentSoundData.volume;
        }
        return backgroundMusicVolumeFactor;
    }

    private void Start()
    {
        GlobalEventManager.Instance.OnPlaySoundEffect += PlaySE;
        GlobalEventManager.Instance.OnPlayBackgroundMusic += PlayBackgroundMusic;

        GlobalEventManager.Instance.OnStopBackgroundMusic += StopBackgroundMusic;
        GlobalEventManager.Instance.OnRePlayBackgroundMusic += RePlayBackgroundMusic;

        GlobalEventManager.Instance.OnPauseBackgroundMusic += PauseBackgroundMusic;
        GlobalEventManager.Instance.OnResumeBackgroundMusic += ResumeBackgroundMusic;

        GlobalEventManager.Instance.OnTalkVoice += PlayVoice;
    }
    public void PlayVoice(EntityType entityType)
    {
        SoundEffectData voiceData = null;
        switch (entityType)
        {
            case EntityType.Maki:
                voiceData = makiVoiceSoundData;
                break;
            case EntityType.Sae:
                voiceData = saeVoiceSoundData;
                break;
        }

        if (voiceData != null)
        {
            voiceSource.currentSoundData = voiceData;
            voiceSource.audioSource.clip = voiceData.clip;
            voiceSource.audioSource.volume = voiceData.volume * seVolumeFactor;
            voiceSource.audioSource.pitch = voiceData.pitch;
            voiceSource.audioSource.Play();
        }
    }
    public void PlayBackgroundMusic(SoundEffectData soundData)
    {
        if (backgroundMusicSource == null)
        {
            Debug.LogWarning("Background music source is not set in SoundManager.");
            return;
        }
        backgroundMusicSource.currentSoundData = soundData;
        backgroundMusicSource.audioSource.clip = soundData.clip;
        backgroundMusicSource.audioSource.volume = soundData.volume * backgroundMusicVolumeFactor;
        backgroundMusicSource.audioSource.pitch = soundData.pitch;
        backgroundMusicSource.audioSource.Play();
    }
    public void StopBackgroundMusic()
    {
        if (backgroundMusicSource == null)
        {
            Debug.LogWarning("Background music source is not set in SoundManager.");
            return;
        }
        backgroundMusicSource.audioSource.Stop();
    }
    public void RePlayBackgroundMusic()
    {
        if (backgroundMusicSource == null)
        {
            Debug.LogWarning("Background music source is not set in SoundManager.");
            return;
        }
        backgroundMusicSource.audioSource.Play();
    }
    public void PauseBackgroundMusic()
    {
        if (backgroundMusicSource == null || backgroundMusicSource.audioSource == null)
            return;

        backgroundMusicSource.audioSource.Pause();
    }

    public void ResumeBackgroundMusic()
    {
        if (backgroundMusicSource == null || backgroundMusicSource.audioSource == null)
            return;

        backgroundMusicSource.audioSource.UnPause();
    }
    public void PlaySE(SoundEffectData soundData)
    {
        if (soundData == null)
        {
            Debug.LogWarning("SoundEffectData is null.");
            return;
        }

        if (seAudioSources == null || seAudioSources.Count == 0)
        {
            Debug.LogWarning("SE pool not initialized. Initializing now.");
            InitSEPool();
        }
        AudioSourceData source = GetAvailableSEAudioSource();
        if (source == null)
        {
            Debug.LogWarning("No available AudioSource for SE");
            return;
        }

        source.audioSource.clip = soundData.clip;
        source.audioSource.volume = soundData.volume * seVolumeFactor;
        source.audioSource.pitch = soundData.pitch;
        source.audioSource.Play();
        source.currentSoundData = soundData; // 現在の効果音データを更新
    }

    private AudioSourceData GetAvailableSEAudioSource()
    {
        foreach (var source in seAudioSources)
        {
            if (!source.audioSource.isPlaying)
                return source;
        }

        // 全部再生中だった場合、最初のを使い回す（※オプション）
        return seAudioSources[0];
    }
}