
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyBulletController : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 5f;
    public float damage = 10f;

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
    Debug.Log("Enemy bullet collided with: " + collision.gameObject.name);

    DroneHealth droneHealth =
        collision.collider.GetComponentInParent<DroneHealth>();

    if (droneHealth != null)
    {
        droneHealth.TakeDamage(damage);
        Debug.Log("ENEMY BULLET HIT THE DRONE!");
    }

    Destroy(gameObject);
}

}
