using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class Volume : MonoBehaviour
    {
    public static Volume Instance;

    public AudioMixer mainMixer;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved volume
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 0f);  // 0 dB default
        mainMixer.SetFloat("MusicVolume", savedVolume);
    }

    public void SetMusicVolume(float volume)
    {
        // Slider gives 0–1, convert to dB
        float dB = Mathf.Log10(volume <= 0 ? 0.0001f : volume) * 20f;

        mainMixer.SetFloat("MusicVolume", dB);
        PlayerPrefs.SetFloat("MusicVolume", dB);
    }
    }

 
