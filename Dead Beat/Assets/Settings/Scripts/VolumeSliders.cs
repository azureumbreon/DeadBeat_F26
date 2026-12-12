using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider slider;
    [SerializeField] private string parameterName = "MasterVolume";

    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat(parameterName, 1f);
        slider.value = savedVolume;
        SetVolume(savedVolume);

        slider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float value)
    {
        float dB = Mathf.Log10(value) * 20f;
        audioMixer.SetFloat(parameterName, dB);

        PlayerPrefs.SetFloat(parameterName, value);
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(SetVolume);
        PlayerPrefs.Save();
    }
}