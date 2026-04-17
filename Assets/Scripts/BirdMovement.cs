using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class BirdMovement : MonoBehaviour
{
    public float flapForce = 5f;
    public float gravityMultiplier = 2f;
    public float tiltMultiplier = 5f;
    public float maxTilt = 45f;
    private Rigidbody rb;
    public AudioSource audioSource;
    public AudioClip flapSound;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Flap();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity += Vector3.up * Physics.gravity.y * (gravityMultiplier - 1) * Time.fixedDeltaTime;

        HandleRotation();
    }

    void Flap()
    {
        rb.linearVelocity = new Vector3(0, flapForce, 0);
        audioSource.PlayOneShot(flapSound , 0.3f);
    }

    void HandleRotation()
    {
        float tilt = Mathf.Clamp(rb.linearVelocity.y * tiltMultiplier, -maxTilt, maxTilt);
        Vector3 currentRotation = transform.eulerAngles;
        transform.rotation = Quaternion.Euler(tilt, currentRotation.y, 0);
    }
}