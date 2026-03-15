using UnityEngine;

public class GravitySystem2D : MonoBehaviour
{
    [Header("Newton Gravity")]
    public float G = 10f;
    public float minDistance = 0.5f; 
    private GravityBody[] bodies;

    void Start()
    {
        bodies = FindObjectsOfType<GravityBody>();
    }
    void FixedUpdate()
    {
        if (bodies == null || bodies.Length < 2) return;
        for (int i = 0; i < bodies.Length; i++)
        {
            for (int j = i + 1; j < bodies.Length; j++)
            {
                ApplyGravity(bodies[i], bodies[j]);
            }
        }
    }
    void ApplyGravity(GravityBody a, GravityBody b)
    {
        if (a == null || b == null) return;
        Vector2 dir = (Vector2)b.transform.position - (Vector2)a.transform.position;
        float dist = dir.magnitude;
        if (dist < minDistance) dist = minDistance;
        float forceMag = G * a.rb.mass * b.rb.mass / (dist * dist);
        Vector2 force = dir.normalized * forceMag;
        a.rb.AddForce(force);
        b.rb.AddForce(-force);
    }
}