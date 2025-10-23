using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixerGroup musicMixerGroup;
    public AudioMixerGroup sfxMixerGroup;
    
    [Header("Music")]
    public AudioSource musicSource;
    public List<AudioClip> musicTracks;
    
    [Header("Sound Effects")]
    public AudioSource sfxSource;
    public List<SoundEffect> soundEffects;
    
    [System.Serializable]
    public class SoundEffect
    {
        public string name;
        public AudioClip clip;
        public float volume = 1f;
        public bool loop = false;
    }
    
    public static AudioManager Instance;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        // Initialize audio sources
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.outputAudioMixerGroup = musicMixerGroup;
            musicSource.loop = true;
        }
        
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.outputAudioMixerGroup = sfxMixerGroup;
        }
        
        // Play random music track
        if (musicTracks.Count > 0)
        {
            PlayMusic(Random.Range(0, musicTracks.Count));
        }
    }
    
    public void PlayMusic(int trackIndex)
    {
        if (trackIndex >= 0 && trackIndex < musicTracks.Count && musicSource != null)
        {
            musicSource.clip = musicTracks[trackIndex];
            musicSource.Play();
        }
    }
    
    public void PlaySound(string soundName)
    {
        SoundEffect sound = soundEffects.Find(s => s.name == soundName);
        if (sound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(sound.clip, sound.volume);
        }
    }
    
    public void PlaySoundAtPosition(string soundName, Vector3 position)
    {
        SoundEffect sound = soundEffects.Find(s => s.name == soundName);
        if (sound != null)
        {
            AudioSource.PlayClipAtPoint(sound.clip, position, sound.volume);
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
        }
    }
    
    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = volume;
        }
    }
    
    public void PauseMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Pause();
        }
    }
    
    public void ResumeMusic()
    {
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.UnPause();
        }
    }
    
    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
}