
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyCombat : MonoBehaviour
{
    [Header("Detection")]
    public Transform player;
    public float detectionRange = 8f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public float aimingTime = 1f;

    private NavMeshAgent agent;
    private LineRenderer aimLine;
    private ParticleSystem muzzleFlash;

    private float nextFireTime;
    private bool isAiming = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        aimLine = GetComponentInChildren<LineRenderer>();
        muzzleFlash = GetComponentInChildren<ParticleSystem>();
    }

    void Start()
    {
        if (aimLine != null)
        {
            aimLine.startColor = Color.red;
            aimLine.endColor = Color.red;
            aimLine.enabled = false;
        }

        if (muzzleFlash != null)
        {
            muzzleFlash.Stop();
        }
    }

    void Update()
    {
        if (player == null)
            return;

        if (aimLine != null)
        {
            aimLine.SetPosition(0, aimLine.transform.position);
            aimLine.SetPosition(1, player.position);
        }

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            agent.isStopped = true;

            Vector3 direction = player.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    5f * Time.deltaTime
                );
            }

            if (!isAiming && Time.time >= nextFireTime)
            {
                StartCoroutine(AimAndShoot());
            }
        }
        else
        {
            agent.isStopped = false;

            if (aimLine != null)
                aimLine.enabled = false;
        }
    }

    IEnumerator AimAndShoot()
    {
        isAiming = true;

        if (aimLine != null)
            aimLine.enabled = true;

        yield return new WaitForSeconds(aimingTime);

        if (aimLine != null)
            aimLine.enabled = false;

        if (player != null &&
            Vector3.Distance(transform.position, player.position)
            <= detectionRange)
        {
            Shoot();
        }

        nextFireTime = Time.time + fireRate;
        isAiming = false;
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        // Play muzzle flash
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        Vector3 direction =
            (player.position - firePoint.position).normalized;

        Quaternion rotation = Quaternion.LookRotation(direction);

        Instantiate(
            bulletPrefab,
            firePoint.position,
            rotation
        );
    }
}
