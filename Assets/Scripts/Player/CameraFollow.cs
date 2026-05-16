using UnityEngine;

/// <summary>
/// Simple third-person camera that follows the player car.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Vector3 offset = new Vector3(0f, 8f, -14f);
    public float followSpeed = 5f;
    public float rotationSpeed = 3f;

    private Transform target;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
            return;
        }

        Vector3 desiredPos = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);

        Vector3 lookTarget = target.position + target.forward * 5f + Vector3.up * 2f;
        Quaternion desiredRot = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotationSpeed * Time.deltaTime);
    }
}
