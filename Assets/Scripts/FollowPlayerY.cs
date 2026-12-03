using UnityEngine;

public class FollowPlayerY : MonoBehaviour
{

    [SerializeField] GameObject Player;
    Player playerScript;
    BoxCollider2D BC;

    [Header("Adjustments")]
    [SerializeField] float zOffset;
    [SerializeField] float yBuffer;
    [SerializeField] bool ActiveInRiver;

    void Start()
    {

        playerScript = Player.GetComponent<Player>();
        if (GetComponent<BoxCollider2D>() != null)
            BC = GetComponent<BoxCollider2D>();
    
    }

    void Update()
    {
        
            transform.position = new Vector3(transform.position.x, Player.transform.position.y + yBuffer, zOffset);

        if (ActiveInRiver)
        { 
            if (playerScript.InRiver)
                BC.enabled = true;
            else
                BC.enabled = false;
        }

    }

}
