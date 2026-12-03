using UnityEngine;
using System.Collections.Generic;

public class TreeSpawner : MonoBehaviour
{

    public Vector2 bottomLeft;
    public Vector2 topRight;

    private List<GameObject> Trees = new List<GameObject>();

    [SerializeField] Transform parentObject;
    [SerializeField] Player playerScript;
    [SerializeField] Vector2 CameraTrackingPosition;

    [Header("Adjustments")]
    [SerializeField] float riverLeft;
    [SerializeField] float riverRight;
    [SerializeField] int totalTrees;
    [SerializeField] float spawnDistance;
    [SerializeField] float playerSpawnDistance;
    [SerializeField] float minSize;
    [SerializeField] float maxSize;
    [SerializeField] float treeSpawnInterval;
    [SerializeField] Vector2 ScreenBuffer;

    [Header("TreeAssets")]
    [SerializeField] GameObject Tree1;
    [SerializeField] GameObject Tree2;

    void Start()
    {

        CameraTrackingPosition = Camera.main.transform.position;
        SetScreenRanges();
        spawnTreesInRectangle(bottomLeft, topRight, totalTrees);

    }

    private void Update()
    {

        SetScreenRanges();

    }

    void spawnTreesInRectangle(Vector2 bottomLeft, Vector2 topRight, int maxTrees)
    {
        //Debug.Log($"Spawning trees in rectangle: {bottomLeft},{topRight}");
        int attempts = 0;
        int spawnedTrees = 0;

        while (spawnedTrees < maxTrees)
        {

            if (trySpawnTree(bottomLeft, topRight, getRandomTree()))
                spawnedTrees++;

            attempts++;
            if (attempts > 100)
            {

                //Debug.LogError("Too many attempts to spawn trees");
                return;
            
            }
            
        }
    
    }
    GameObject getRandomTree()
    { 
    
        GameObject prefabVariant;

        int randomTree = Random.Range(0, 100);
        if (randomTree < 50)
            prefabVariant = Tree1;
        else
            prefabVariant = Tree2;

        return prefabVariant;
    
    }

    void SetScreenRanges()
    { 
    
        Camera cam = Camera.main;

        bottomLeft = cam.ViewportToWorldPoint(Vector3.zero);
        topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, 0));

        if (Vector2.Distance(Camera.main.transform.position, CameraTrackingPosition) > treeSpawnInterval)
        { 
        
            CameraTrackingPosition = Camera.main.transform.position;
            spawnTreesInRectangle(bottomLeft + ScreenBuffer, topRight + ScreenBuffer, totalTrees);
        
        }
    
    }

    bool trySpawnTree(Vector2 bottomLeft, Vector2 topRight, GameObject prefabVariant)
    {
        if (tryGetValidPosition(bottomLeft, topRight, out Vector2 Position))
        { 
        
            GameObject tree = Instantiate(prefabVariant, Position, Quaternion.identity);
            tree.transform.parent = parentObject;
            Trees.Add(tree);

            tree.transform.localScale = tree.transform.localScale * Random.Range(minSize, maxSize);
            SpriteRenderer sp = tree.GetComponent<SpriteRenderer>();
            sp.sortingOrder = Mathf.RoundToInt(-tree.transform.position.y * 100);

            parentObject.gameObject.name = $"Trees ({Trees.Count})";

            return true;
        
        }

        //Debug.Log($"Invalid position: {Position}");
        return false;

    }

    bool tryGetValidPosition(Vector2 bottomLeft, Vector2 topRight, out Vector2 Position)
    {
    
        //0 is left side of screen, 50 is right side of screen
        int spawnSide = Random.Range(0, 100);
        float x = 0;

        if (spawnSide < 50)
            x = Random.Range(bottomLeft.x, riverLeft);
        else
            x = Random.Range(riverRight, topRight.x);

        Position = new Vector2(x, Random.Range(bottomLeft.y, topRight.y));

        if (Vector2.Distance(playerScript.PlayerSpawnPoint, Position) < playerSpawnDistance)
                return false;

        for (int i = 0; i < Trees.Count; i++)
        {

            if (Vector2.Distance(Position, Trees[i].transform.position) < spawnDistance)
                return false;

        }

        return true;
    
    }

}
