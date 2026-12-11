using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct SoundData
{
    [SerializeField] private AudioClip _audio;
    [SerializeField] private string _name;

    [Range(0f, 1f)]
    [SerializeField] private float _volume;

    public AudioClip Audio => _audio;
    public string Name => _name;
    public float Volume => _volume;
}

public class AudioController : MonoBehaviour
{
    public static AudioController Instance { get; private set; }

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioDistortionFilter _distortionFilter;
    [SerializeField] private float _distortionTimeValue = 0.4f;
    [SerializeField] private SoundData[] _soundData;

    private Dictionary<string, SoundData> _sounds;
    private Coroutine _coroutine;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitSounds();
    }

    private void InitSounds()
    {
        _sounds = new Dictionary<string, SoundData>();

        foreach (var sound in _soundData)
        {
            if(sound.Audio != null)
            {
                _sounds.Add(sound.Name, sound);
            }
        }
    }

    public void PlaySound(string soundName)
    {
        if(_sounds.TryGetValue(soundName, out SoundData data))
        {
            _audioSource.PlayOneShot(data.Audio, data.Volume);
        }
    }

    public void SetDistortion(bool enable, float gain)
    {
        _distortionFilter.enabled = enable;
        _distortionFilter.distortionLevel = gain;
    }

    public void PlayDistortion(float gain)
    {
        if (_coroutine == null) _coroutine = StartCoroutine(DistortionTime(gain));
    }

    public IEnumerator DistortionTime(float gain)
    {
        SetDistortion(true, gain);

        yield return new WaitForSeconds(_distortionTimeValue);

        SetDistortion(false, 0);

        _coroutine = null;
    }
}
