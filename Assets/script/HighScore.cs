using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HighScore : MonoBehaviour
{
    static public int score = 1000;
    private Text scoreText;

    void Awake()
    {
        score = PlayerPrefs.GetInt("HighScore", 1000);
        PlayerPrefs.SetInt("HighScore", score);
        scoreText = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (scoreText != null)
        {
            scoreText.text = "最高分:" + score;
        }

        if (score > PlayerPrefs.GetInt("HighScore", 1000))
        {
            PlayerPrefs.SetInt("HighScore", score);
        }
    }
}
