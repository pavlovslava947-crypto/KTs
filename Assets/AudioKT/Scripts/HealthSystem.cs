using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int _health = 3;
    [SerializeField] private float _deathSpeed = 1.5f;
    [SerializeField] private Collider2D _col;
    public float Health => _health;
    public event Action<int> OnHealthChanged;
    public event Action OnPlayerDie;

    public void TakeDamage(int amount)
    {
        _health -= amount;
        OnHealthChanged?.Invoke(_health);

        Debug.Log("хп наняслось");

        if(_health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        OnPlayerDie?.Invoke();
        _col.enabled = false;

        AudioController.Instance.PlaySound("Death");

        Destroy(gameObject, _deathSpeed);
    }
}
