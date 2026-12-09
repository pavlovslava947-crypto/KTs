using System.Collections;
using UnityEngine;

public class Explorer : MonoBehaviour
{
    [SerializeField] private Transform _explorerPoint;
    [SerializeField] private float _radius = 2f;
    [SerializeField] private float _force;
    [SerializeField] private float _spriteLifeTime = 1.5f;
    [SerializeField] private LayerMask _boomObjectMask;
    [SerializeField] private bool _playAwake;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    private Collider2D[] _colliders;

    void Start()
    {
        _spriteRenderer.enabled = false;

        _colliders = Physics2D.OverlapCircleAll(_explorerPoint.position, _radius, _boomObjectMask);

        if (_explorerPoint != null && _colliders.Length > 0)
        {
            if (_playAwake) Explore();
        }
    }

    public void Explore()
    {
        StartCoroutine(SpriteActiveTime());

        foreach (Collider2D collider in _colliders)
        {
            Rigidbody2D rb = collider.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                Vector2 moveDir = rb.position - (Vector2)transform.position;
                rb.AddForce(moveDir.normalized * _force, ForceMode2D.Impulse);
            }
        }

  
    }

    private IEnumerator SpriteActiveTime()
    {
        _spriteRenderer.enabled = true;

        yield return new WaitForSeconds(_spriteLifeTime);

        _spriteRenderer.enabled = false;
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_explorerPoint.position, _radius);
    }

}
