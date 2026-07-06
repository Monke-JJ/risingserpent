using UnityEngine;

/// <summary>
/// Smoothly follows the player's vertical position. Attach to Main Camera.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = new Vector3(0f, target.position.y, 0f) + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }
}
