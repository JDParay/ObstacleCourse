using UnityEngine;

public class MovingPlatformLoop : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;

    private Transform target;

    void Start()
    {
        target = pointB; // start moving toward pointB
    }

    void Update()
    {
        // move platform toward the target point
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // check if we reached the target
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            // switch target to the other point
            target = (target == pointA) ? pointB : pointA;
        }
    }

    // Optional: move player with platform
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
            col.transform.SetParent(transform);
    }

    void OnCollisionExit(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
            col.transform.SetParent(null);
    }
}
