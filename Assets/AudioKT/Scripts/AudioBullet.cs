using UnityEngine;

public class AudioBullet : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Damageble"))
        {
            AudioController.Instance.PlaySound("Hit1");

            Destroy(gameObject);
        }
    }
}
