using UnityEngine;

public class PlatformScript : MonoBehaviour
{

    public float timePassed;
    public float Speed;

    [Header("Adjustments")]
    [SerializeField] public float StartSpeed;
    [SerializeField] float DespawnArea;
    [SerializeField] float PlatformSize;
    [SerializeField] float AccelerationRate;

    PlatformManager Manager;

    private void Update()
    {

        Speed = StartSpeed + (timePassed / AccelerationRate);

    }

    void Start()
    {

        PolygonCollider2D collider;
        collider = gameObject.AddComponent<PolygonCollider2D>();
        collider.isTrigger = true;
        
        transform.localScale = new Vector3(PlatformSize, PlatformSize, PlatformSize);

    }

    void FixedUpdate()
    {

        transform.position = transform.position + new Vector3(0, -Speed, 0);

        if (transform.position.y < DespawnArea)
        {

            Manager.RemovePlatFromList(gameObject);
            Destroy(gameObject);
        
        }

    }

    public void SetManager(PlatformManager ManagerScipt)
    {

        Manager = ManagerScipt;
    
    }

}
