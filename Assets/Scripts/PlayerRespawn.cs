using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Transform playerRoot;
    private Vector3 startPosition;

    void Start()
    {
        playerRoot = transform.parent; // the PlayerPrefab object
        startPosition = playerRoot.position;  // remember where it starts
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Touched: " + other.name + " | tag: " + other.tag);

        if (other.CompareTag("Enemy"))
        {
            playerRoot.position = startPosition;  // send player BACK
        }
    }
}