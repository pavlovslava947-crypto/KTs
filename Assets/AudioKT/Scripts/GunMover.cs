using UnityEngine;
using UnityEngine.InputSystem;

public class GunMover : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private InputAction _moveAction;
    [SerializeField] private float _speed = 2f;

    private float _moveValue;

    private void OnEnable()
    {
        _moveAction.performed += GetMovementValue;
        _moveAction.canceled += GunStopping;
        _moveAction.Enable();
    }

    private void OnDisable()
    {
        _moveAction.performed -= GetMovementValue;
        _moveAction.canceled -= GunStopping;
        _moveAction.Disable();
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_moveValue * _speed, _rb.linearVelocity.y);
    }

    private void GetMovementValue(InputAction.CallbackContext context)
    {
        _moveValue = _moveAction.ReadValue<float>();
    }

    private void GunStopping(InputAction.CallbackContext context)
    {
        _moveValue = 0f;
    }
}
