using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Vector3 respawnPoint;
    public Transform startPoint; // initial spawn point

    void Start()
    {
        respawnPoint = startPoint.position;
        Debug.Log("Start Point set at: " + respawnPoint);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            respawnPoint = other.transform.position;
            Debug.Log("Checkpoint reached! New respawn point: " + respawnPoint);
        }
        else if (other.CompareTag("Hazard"))
        {
            Debug.Log("Hazard triggered! Respawning...");
            Respawn();
        }
    }

    public void Respawn()
    {
        transform.position = respawnPoint;
        Rigidbody rb = GetComponent<Rigidbody>();
        if(rb != null) rb.velocity = Vector3.zero; // reset motion
        Debug.Log("Player respawned at: " + respawnPoint);
    }
}
