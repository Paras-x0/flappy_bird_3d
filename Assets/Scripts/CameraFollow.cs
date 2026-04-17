using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform bird;
    public float smoothSpeed = 2f;
    public float yOffset = 2f;

    void LateUpdate()
    {
        Vector3 desiredPosition = new Vector3(
            transform.position.x,
            bird.position.y + yOffset,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}