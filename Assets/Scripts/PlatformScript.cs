using UnityEngine;

public class PlatformScript : MonoBehaviour
{

    public float timePassed;
    float Acceleration;

    [Header("Adjustments")]
    [SerializeField] public float PlatformStartSpeed;
    [SerializeField] float DespawnArea;
    [SerializeField] float PlatformSize;
    [SerializeField] float AccelerationRate;

    PlatformManager Manager;

    private void Update()
    {

        Manager.maxSpeed = PlatformStartSpeed + Acceleration;
        Acceleration = timePassed / AccelerationRate;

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

        transform.position = transform.position + new Vector3(0, -PlatformStartSpeed - Acceleration, 0);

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
