using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private AudioMixer _master;
    [SerializeField] private GameObject _audioPanel;

    private void Start()
    {
        if(_volumeSlider != null)
        {
            _volumeSlider.value = PlayerPrefs.GetFloat("SavedVolume", 1f);
        }
    }
    public void OnValueChanged(float value)
    {
        float clampedValue = Mathf.Clamp(value, 0.0001f, 1f);
       if(_master != null) _master.SetFloat("MasterVolume", Mathf.Log10(clampedValue) * 20f);

        SaveVolume(clampedValue);
    }

    private void SaveVolume(float value)
    {
        PlayerPrefs.SetFloat("SavedVolume", value);
        PlayerPrefs.Save();
    }

    public void OnVFXToggleChanged(bool toggle)
    {
        toggle = !toggle;

        float currentVolume = Mathf.Log10(_volumeSlider.value) * 20f;

        float volume = !toggle ? currentVolume : currentVolume = -80f;

        _master.SetFloat("VFXenable", volume);
    }

    public void OnMusicToggleChanged(bool toggle)
    {
        toggle = !toggle;

        float currentVolume = Mathf.Log10(_volumeSlider.value) * 20f;

        float volume = !toggle ? currentVolume : currentVolume = -80f;

        _master.SetFloat("MusicEnable", volume);
    }

    public void OnAudioPanelToggle()
    {
        if(_audioPanel != null && !_audioPanel.activeInHierarchy) Time.timeScale = 1f;
        else Time.timeScale = 0f;
    }
}
