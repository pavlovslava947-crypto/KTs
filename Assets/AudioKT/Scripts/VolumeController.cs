using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private AudioMixer _master;
  
    private void Start()
    {
        _volumeSlider.value = 1f;
    }
    public void OnValueChanged(float value)
    {
        float clampedValue = Mathf.Clamp(value, 0.0001f, 1f);
        _master.SetFloat("MasterVolume", Mathf.Log10(clampedValue) * 20f);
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
}
