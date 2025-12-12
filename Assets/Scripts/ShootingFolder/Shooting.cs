using UnityEngine;
using UnityEngine.UI;
public class Shooting : MonoBehaviour
{
    private Camera mainCam;
    private Vector3 mousePos;

    public GameObject bullet;
    public Transform bulletTransform;

    public bool canFire = true;
    private float timer;
    public float timeBetween = 0.2f;

    public AudioClip shootAudioClip;

    private bool facingLeft;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {

        mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 direction = mousePos - transform.position;


        facingLeft = transform.root.localScale.x < 0;

        float rotZ = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;


        if (facingLeft)
        {
            rotZ += 180f;
        }

        transform.rotation = Quaternion.Euler(0, 0, rotZ);


        if (!canFire)
        {
            timer += Time.deltaTime;
            if (timer >= timeBetween)
            {
                timer = 0;
                canFire = true;
            }
        }


        if (Input.GetMouseButton(0) && canFire)
        {
            canFire = false;
            FireSound.instance.PlaySFX(shootAudioClip);
            Instantiate(bullet, bulletTransform.position, transform.rotation);
        }
    }
}