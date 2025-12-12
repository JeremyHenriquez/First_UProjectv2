using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Scoring : MonoBehaviour

{
    public static int score;
    public Text scoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
        
    }

    public void Add(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }
    public void resetScore()
    {
        score = 0;
        scoreText.text = "Score: " + score;
    }
    public void validate()
    {
        int[] highScores = new int[5];

        for(int i = 0; i < 5; i++)
        {
            highScores[i] = PlayerPrefs.GetInt("HighScore"+i,0);
        }
        for (int i = 0; i< 5; i++)
        {
            if (highScores[i]<score)
            {
                for(int j = 4; j > i; j--)
                {
                    highScores[j] = highScores[j-1];
                }
                highScores[i] = score;
                break;
            }
        }

        for(int i = 0; i<5; i++)
        {
            PlayerPrefs.SetInt("HighScore" + i, highScores[i]);
        }
        PlayerPrefs.Save();
    }
}
