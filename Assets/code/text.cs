using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    public PlayerController2D player; // arrastra aquí tu player
    private TMP_Text scoreText;

    void Start()
    {
        scoreText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (player != null)
        {
            scoreText.text = "" + player.puntos;
        }
    }
}
