using UnityEngine;
public class CameraFollowLerp : MonoBehaviour
{
    public Transform target;
    public float smooth = 3f; 

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desired = new Vector3(target.position.x, target.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smooth);
    }
}