using UnityEngine;

public class Tree : MonoBehaviour
{

    [SerializeField] GameObject Shadow;

    void Start()
    {

        SpriteRenderer shadowSP = Shadow.GetComponent<SpriteRenderer>();
        shadowSP.sortingOrder = GetComponent<SpriteRenderer>().sortingOrder - 1;
       
    }

}
