
using UnityEngine;

public class DroneWeapon : MonoBehaviour
{
    [Header("Missile Settings")]
    public GameObject missilePrefab;
    public Transform missileSpawnPoint;
    public AudioSource audioSource;

    [Header("Firing Settings")]
    public float fireRate = 0.5f;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) &&
            Time.time >= nextFireTime)
        {
            FireMissile();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FireMissile()
    {
        if (missilePrefab == null || missileSpawnPoint == null)
        {
            Debug.LogWarning("Missile prefab or spawn point is missing!");
            return;
        }
        if (audioSource != null)
{
    audioSource.Play();
}
Debug.Log("Drone Position: " + transform.position);
Debug.Log("Missile Spawn Position: " + missileSpawnPoint.position);

        Instantiate(
            missilePrefab,
            missileSpawnPoint.position,
            missileSpawnPoint.rotation
        );
    }
}
