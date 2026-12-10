using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoting : MonoBehaviour
{
    [SerializeField] private GameObject _bullet;
    [SerializeField] Transform _firePoint;
    [SerializeField] private float _force = 30f;
    [SerializeField] private InputAction _shootAction;

    private void OnEnable()
    {
        _shootAction.performed += Shoot;
        _shootAction.Enable();
    }

    private void OnDisable()
    {
        _shootAction.performed -= Shoot;
        _shootAction.Disable();
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        GameObject bullet = Instantiate(_bullet, _firePoint);

        bool secces = bullet.TryGetComponent<Rigidbody2D>(out var rb);

        if (secces)
        {
            rb.AddForce(-Vector2.left * _force, ForceMode2D.Impulse);
            AudioController.Instance.PlaySound("GunShot1");
        }
    }


}
