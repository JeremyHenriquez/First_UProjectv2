using System.Collections;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public float delayBeforeNextScene = 3f;
    public float duration;
    public float timer;
    public Scoring score;
    public bool isTransitioning = false;
    public AudioClip fail;
    public AudioClip success;
    public GameObject winPanel;

    void OnEnable()
    {
        if (SceneManager.GetActiveScene().buildIndex == 3)
        {
            score.resetScore();
        }
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0 && !isTransitioning)
        {
            if(SceneManager.GetActiveScene().buildIndex != 5)
            {
                isTransitioning = true;
                StartCoroutine(transition());
                
            }else if (SceneManager.GetActiveScene().buildIndex == 5)
            {
                isTransitioning = true;
                score.validate();
                FireSound.instance.PlaySFX(success);
                Time.timeScale = 0;
                winPanel.SetActive(true);
            }
        }
        if(timer >= duration && !isTransitioning)
        {
            score.Add(-5);
            isTransitioning = true;
            StartCoroutine(restartScene());
        }
    }

    IEnumerator transition()
    {
        yield return new WaitForSeconds(delayBeforeNextScene);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    IEnumerator restartScene()
    {
        FireSound.instance.PlaySFX(fail);
        yield return new WaitForSeconds(delayBeforeNextScene);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
}