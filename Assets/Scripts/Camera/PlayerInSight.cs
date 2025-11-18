using UnityEngine;

public class PlayerInSight : MonoBehaviour
{
    public Transform target;
    public float distance = 3f;
    public float smooth = 10f;
    public LayerMask collisionMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void LateUpdate()
    {
        Vector3 desiredPos = target.position - target.forward * distance;
        Ray ray = new Ray(target.position, desiredPos - target.position);

        if (Physics.Raycast(ray, out RaycastHit hit, distance, collisionMask))
        {
            // Move camera to just before the wall
            Vector3 hitPos = hit.point + hit.normal * 0.2f;
            transform.position = Vector3.Lerp(transform.position, hitPos, Time.deltaTime * smooth);
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * smooth);
        }

        transform.LookAt(target);
    }
}
