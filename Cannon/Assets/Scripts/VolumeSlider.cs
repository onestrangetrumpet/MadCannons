using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public Slider slider;

    void Start()
    {
        // Load saved volume (convert from dB → normalized)
        float dB = PlayerPrefs.GetFloat("MusicVolume", 0f);
        float normalized = Mathf.Pow(10f, dB / 20f);

        slider.value = normalized;

        slider.onValueChanged.AddListener(OnVolumeChanged);
    }

    void OnVolumeChanged(float value)
    {
        Volume.Instance.SetMusicVolume(value);
    }

}
