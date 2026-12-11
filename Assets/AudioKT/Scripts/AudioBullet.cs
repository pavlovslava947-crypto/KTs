using UnityEngine;

public class AudioBullet : MonoBehaviour
{
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _deathSpeed = 1.5f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Damageble"))
        {
            AudioController.Instance.PlaySound("Hit1");
            AudioController.Instance.PlayDistortion(0.7f);

            bool succses = collision.collider.TryGetComponent<HealthSystem>(out var damageble);
            if (succses) damageble.TakeDamage(_damage);
        }

        Destroy(gameObject, _deathSpeed);
    }
}
