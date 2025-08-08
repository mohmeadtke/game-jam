using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // drag your player here in the Inspector
    public float smoothSpeed = 0.125f; // for smooth movement
    public Vector3 offset; // optional, to shift the camera's position

    void LateUpdate()
    {
        Vector3 desiredPosition = new Vector3(player.position.x, transform.position.y, transform.position.z) + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
