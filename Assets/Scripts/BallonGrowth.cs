using JetBrains.Annotations;
using UnityEngine;

public class BallonGrowth : MonoBehaviour
{
    public float max = .60f;
    public float growrate = .15f;

    public LevelManager levelManager;
    public float timer;
    private float duration;

    void Start()
    {
        duration = levelManager.duration;
        InvokeRepeating("grow",1.5f,2f);
    }
    public void grow()
    {
        if (transform.localScale.x < max) { 
            transform.localScale += new Vector3(growrate, growrate, 0);

            timer = 0;
        }else{
            timer += 2;
            if (timer >= duration)
            {
                Destroy(gameObject);
            }
        }

    }
    void Update()
    {
        
    }
}
