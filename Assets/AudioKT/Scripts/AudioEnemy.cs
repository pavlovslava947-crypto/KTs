using UnityEngine;

public class AudioEnemy : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _speed = 3f;
    private Transform _playerTransform;
   
    void Awake()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        bool sucsess = playerObj.TryGetComponent<Transform>(out var playerTransform);
        if(sucsess) _playerTransform = playerTransform;
    }

    
    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(-1 * _speed, _rb.linearVelocity.y);
    }
}
