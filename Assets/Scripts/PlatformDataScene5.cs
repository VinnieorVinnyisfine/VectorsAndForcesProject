using UnityEngine;

public class PlatformData : MonoBehaviour
{
    public float platformWidth = 10f;
    public float surfaceY;

    void Start()
    {
        surfaceY = transform.position.y;
    }
}