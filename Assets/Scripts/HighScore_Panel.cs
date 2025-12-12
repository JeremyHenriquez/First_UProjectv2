using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public class HighScore_Panel : MonoBehaviour
{
    public GameObject panel;
    public GameObject title;
    public Transform allScores;
    public Transform ScoreTemplate;
    //public TMP_Text place;
    //public TMP_Text scoreText;

    void Start()
    {

        panel.SetActive(false);

        for(int i = 0; i<5; i++)
        {
            Transform entry = Instantiate(ScoreTemplate,allScores);
            entry.gameObject.SetActive(true);

            TMP_Text place = entry.Find("Placement").GetComponent<TMP_Text>();
            int rank = i + 1;
            switch (rank)
            {
                default:
                    place.text = rank + "TH";
                    break;
                case 1:
                    place.text = "1ST";
                        break;
                case 2:
                    place.text = "2ND";
                        break;
                case 3:
                    place.text = "3RD";
                        break;
            }
            TMP_Text scoreText = entry.Find("Score").GetComponent<TMP_Text>();
            scoreText.text = PlayerPrefs.GetInt("HighScore" + i).ToString();
        }
    }

    public void ShowPanel()
    {
        title.SetActive(false);
        panel.SetActive(true);
    }

    // Update is called once per frame
    public void ClosePanel()
    {
        title.SetActive(true);
        panel.SetActive(false);
    }
}
