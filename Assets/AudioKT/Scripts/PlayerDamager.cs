using UnityEngine;

public class PlayerDamager : MonoBehaviour
{
    [SerializeField] private int _damage = 1;
    [SerializeField] private HealthSystem _playerHealthSystem;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Damageble"))
        {
            _playerHealthSystem.TakeDamage(_damage);
        }
    }
}
