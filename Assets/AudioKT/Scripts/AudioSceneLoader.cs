using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioSceneLoader : MonoBehaviour
{
    [SerializeField] private string _sceneName = "AudioKT";
    [SerializeField] private HealthSystem _playerHealthSystem;

    void OnEnable()
    {
        _playerHealthSystem.OnPlayerDie += SceneReload;
    }


    private void SceneReload()
    {
        SceneManager.LoadScene(_sceneName);
        _playerHealthSystem.OnPlayerDie -= SceneReload;
    }
}
