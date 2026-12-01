using UnityEngine;

public class Victory : MonoBehaviour
{
    public GameObject winText; 

    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.GetComponent<PlayerRespawn>() != null)
        {
            winText.SetActive(true); // show text
            Time.timeScale = 0f;       // freez game
        }
    }
}