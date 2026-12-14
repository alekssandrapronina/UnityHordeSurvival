using UnityEngine;
using UnityEngine.Audio;

// Two types of sound
public enum SoundType { SFX, Music }

public class AudioManager : MonoBehaviour
{
    // Lets other scripts access the manager
    public static AudioManager Instance { get; private set; }

    [SerializeField] AudioMixer _mixer;
    [SerializeField] AudioClip _music;

    AudioMixerGroup _musicGroup;
    AudioMixerGroup _sfxGroup;

    // Must match the group names in the Audio Mixer
    const string MUSIC_GROUP_NAME = "Music";
    const string SFX_GROUP_NAME = "SFX";

    // Must match the exposed parameter names
    const string MASTER_VOLUME_NAME = "MasterVolume";
    const string MUSIC_VOLUME_NAME = "MusicVolume";
    const string SFX_VOLUME_NAME = "SFXVolume";

    void Awake()
    {
        // There should be only one AudioManager
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        Init();
    }

    // Runs once when the game starts
    void Init()
    {
        _musicGroup = _mixer.FindMatchingGroups(MUSIC_GROUP_NAME)[0];
        _sfxGroup = _mixer.FindMatchingGroups(SFX_GROUP_NAME)[0];

        PlayAudio(_music, SoundType.Music, 0.5f, true);
    }

    // Volume control (for the settings menu later), volume: 0.0001 to 1
    public void ChangeMasterVolume(float volume)
    {
        _mixer.SetFloat(MASTER_VOLUME_NAME, Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("Settings.MasterVolume", volume); // remember the setting
        PlayerPrefs.Save();
    }

    public void ChangeMusicVolume(float volume)
    {
        _mixer.SetFloat(MUSIC_VOLUME_NAME, Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("Settings.MusicVolume", volume); // remember the setting
        PlayerPrefs.Save();
    }

    public void ChangeSFXVolume(float volume)
    {
        _mixer.SetFloat(SFX_VOLUME_NAME, Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("Settings.SFXVolume", volume); // remember the setting
        PlayerPrefs.Save();
    }

    // Creates a temporary audio source and plays the clip
    public void PlayAudio(AudioClip audioClip, SoundType soundType, float volume, bool loop)
    {
        GameObject newAudioSource = new(audioClip.name + " Source");
        AudioSource audioSource = newAudioSource.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.loop = loop;

        switch (soundType)
        {
            case SoundType.SFX:
                audioSource.outputAudioMixerGroup = _sfxGroup;
                break;
            case SoundType.Music:
                audioSource.outputAudioMixerGroup = _musicGroup;
                break;
        }

        audioSource.Play();

        // Remove the source after playing, unless it loops
        if (!loop)
        {
            Destroy(newAudioSource, audioClip.length);
        }
    }
}