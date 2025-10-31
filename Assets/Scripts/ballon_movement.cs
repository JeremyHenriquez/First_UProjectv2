
using UnityEngine;

public class ballon_movement : MonoBehaviour
{
    public float speed = 10f;
    public Transform left;
    public Transform right;
    public int direction = 1;
    void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;


        if (transform.position.x >= right.position.x)
        {
            direction = -1;
        }
        else if (transform.position.x <= left.position.x)
        {
            direction = 1;
        }


    }
}
