using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ProximityLight : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float activationDistance = 5f;


    private Light2D light2D;

    void Awake()
    {
        light2D = GetComponent<Light2D>();
    }



    
       
        
    



    void Start()
    {
        //Genius: Auto-find the player if not assigned (requires the "Player" tag)
        if (player == null)
        {
            GameObject p1 = GameObject.FindGameObjectWithTag("Player");
            if (p1 != null) player = p1.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float sqrDist = ((Vector2)player.position - (Vector2)transform.position).sqrMagnitude;
        light2D.enabled = sqrDist <= activationDistance * activationDistance;
    }

   //VISUAL GIZMOS
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, activationDistance);
    }
}