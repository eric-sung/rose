using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)]
        public float volume = 1f;
        [Range(0.1f, 10f)]
        public float pitch = 1f;
        public bool loop = false;
        
        [HideInInspector]
        public AudioSource source;
    }
    
    [Header("Audio Settings")]
    public Sound[] sounds;
    public Sound backgroundMusic;
    
    [Header("Sound Names")]
    public string screwSelectSound = "ScrewSelect";
    public string screwMoveSound = "ScrewMove";
    public string screwTightenSound = "ScrewTighten"; // 螺丝拧紧音效
    public string screwDisSelectSound = "ScrewDisSelectSound";// 取消选择
    public string levelCompleteSound = "LevelComplete";
    public string gameOverSound = "GameOver";
    public string buttonClickSound = "ButtonClick";
    public string singleCompleteSound = "SingleComplete";
    public string undoSound = "Undo"; // 回退操作音效
    
    private void Awake()
    {
        // Initialize background music
        if (backgroundMusic.clip != null)
        {
            backgroundMusic.source = gameObject.AddComponent<AudioSource>();
            backgroundMusic.source.clip = backgroundMusic.clip;
            backgroundMusic.source.volume = backgroundMusic.volume;
            backgroundMusic.source.pitch = backgroundMusic.pitch;
            backgroundMusic.source.loop = true;
        }
        
        // Initialize all sounds
        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }
    
    private void Start()
    {
        // Start playing background music
        PlayBackgroundMusic();
    }
    
    public void PlayBackgroundMusic()
    {
        if (backgroundMusic.source != null)
        {
            backgroundMusic.source.Play();
        }
    }
    
    public void StopBackgroundMusic()
    {
        if (backgroundMusic.source != null)
        {
            backgroundMusic.source.Stop();
        }
    }
    
    public void PlaySound(string name)
    {
        // Find the sound by name
        Sound s = System.Array.Find(sounds, sound => sound.name == name);
        
        if (s != null && s.source != null)
        {
            s.source.Play();
        }
        else
        {
            Debug.LogWarning("Sound " + name + " not found!");
        }
    }
    
    public void StopSound(string name)
    {
        // Find the sound by name
        Sound s = System.Array.Find(sounds, sound => sound.name == name);
        
        if (s != null && s.source != null)
        {
            s.source.Stop();
        }
    }
    
    // Convenience methods for common sounds
    public void PlayScrewSelectSound()
    {
        PlaySound(screwSelectSound);
    }

    public void PlayScrewDisSelectSound()
    {
        PlaySound(screwDisSelectSound);
    }
    
    public void PlayScrewMoveSound()
    {
        PlaySound(screwMoveSound);
    }
    
    public void PlayLevelCompleteSound()
    {
        PlaySound(levelCompleteSound);
    }

    public void PlaySingleCompleteSound()
    {
        PlaySound(singleCompleteSound);
    }
    
    public void PlayGameOverSound()
    {
        PlaySound(gameOverSound);
    }
    
    public void PlayButtonClickSound()
    {
        PlaySound(buttonClickSound);
    }
    
    public void PlayScrewTightenSound()
    {
        PlaySound(screwTightenSound);
    }

    public void PlayUndoSound()
    {
        PlaySound(undoSound);
    }
}
