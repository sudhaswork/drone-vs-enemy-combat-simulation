
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("Drone Movement")]
    public float moveSpeed = 8f;
    public float verticalSpeed = 5f;
    public float acceleration = 5f;

    private Rigidbody rb;

    private float horizontalInput;
    private float forwardInput;
    private float verticalInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // WASD movement
        horizontalInput = Input.GetAxisRaw("Horizontal");
        forwardInput = Input.GetAxisRaw("Vertical");

        // Q and E altitude controls
        verticalInput = 0f;

        if (Input.GetKey(KeyCode.E))
            verticalInput = 1f;

        if (Input.GetKey(KeyCode.Q))
            verticalInput = -1f;
    }

    void FixedUpdate()
    {
        Vector3 movement =
            transform.right * horizontalInput +
            transform.forward * forwardInput;

        movement = Vector3.ClampMagnitude(movement, 1f);

        Vector3 targetVelocity =
            movement * moveSpeed +
            Vector3.up * verticalInput * verticalSpeed;

        rb.linearVelocity = Vector3.Lerp(
            rb.linearVelocity,
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );
    }
}
