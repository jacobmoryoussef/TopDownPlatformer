using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    [SerializeField] float Score;
    [SerializeField] float distanceFromStart;
    [SerializeField] float startingPosition;

    [Header("References")]
    [SerializeField] GameObject Player;
    [SerializeField] TextMeshProUGUI ScoreText;
    [SerializeField] Player playerScript;

    private void Start()
    {

        startingPosition = playerScript.PlayerSpawnPoint.y;

    }

    void Update()
    {
        
        distanceFromStart = (Player.transform.position.y - startingPosition) / 2;

        if (distanceFromStart > Score)
            Score = distanceFromStart;

        Score = Mathf.Round(Score * 10f) / 10f;

        ScoreText.text = "Meters Traveled: " + Score.ToString();

    }

}
