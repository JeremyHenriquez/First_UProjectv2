using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BulletMovement : MonoBehaviour
{
    private Vector3 mousePos;
    private Camera mainCam;
    private Rigidbody2D rb;
    public float force;
    public Scoring score;
    public AudioClip popAudioClip;
    void Start()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        score = FindFirstObjectByType<Scoring>();
        rb = GetComponent<Rigidbody2D>();
        mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 direction = mousePos - transform.position;
        rb.linearVelocity = new Vector2(direction.x,direction.y).normalized * force;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            FireSound.instance.PlaySFX(popAudioClip);
            score.Add(5);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Criminals"))
        {
            Destroy(gameObject);
            score.Add(-1);
        }
        else
        {
            Destroy(gameObject, 6f);
        }
    }

     void Update()
    {
        
    }
}
