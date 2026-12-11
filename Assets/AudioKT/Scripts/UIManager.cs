using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject[] _healthImages;
    [SerializeField] private HealthSystem _healthSystem;
    private int _currentBar = 0;
    void OnEnable()
    {
        _healthSystem.OnHealthChanged += UpdateUI;
    }

    private void OnDisable()
    {
        _healthSystem.OnHealthChanged -= UpdateUI;
    }

    void UpdateUI(int damage)
    {
        int generalBarAmount = _healthImages.Length;

        _healthImages[_currentBar].SetActive(false);

        _currentBar++;

        if (_currentBar > generalBarAmount) return;
    }
}
