using UnityEngine;

public class BallonGrowth : MonoBehaviour
{
    private float max = 1.5f;
    private float growrate = .25f;
    void Start()
    {
        InvokeRepeating("grow",1.5f,2f);
    }
    public void grow()
    {
        if (transform.localScale.x < max) { 
            transform.localScale += new Vector3(growrate, growrate, 0);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
