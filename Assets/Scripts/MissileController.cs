
using UnityEngine;

public class MissileController : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 5f;
    public float damage = 25f;

    public GameObject explosionPrefab;
    public AudioClip explosionSound;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        GameObject hitObject = collision.gameObject;

        if (hitObject.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth =
                hitObject.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            else
            {
                Destroy(hitObject.transform.root.gameObject);
            }
        }
        else if (hitObject.CompareTag("Target"))
        {
            Destroy(hitObject.transform.root.gameObject);
        }

        if (explosionPrefab != null)
        {
            Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(
                explosionSound,
                transform.position,
                1f
            );
        }

        Destroy(gameObject);
    }
}
