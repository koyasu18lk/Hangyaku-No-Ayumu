using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ayumu : MonoBehaviour
{
    public float speed = 5;
    public Transform prefabBullet;
    public float fireRate = 0.1f;
    public float nextFireTime = 0f;


    private bool canMove = false;

    // Start is called before the first frame update
    void Start()
    {
        Invoke("EnablePlayer", 1f);
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        //ayumu，移动
        move(h, v);

        //连续发射子弹
        if (Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireRate;
        }
    
    }

    void EnablePlayer()
    {
        canMove = true;
    }


    //--------------------------移动-----------------------------
    void move(float h, float v)
    {
        Vector3 newPos = transform.position + new Vector3(h, v, 0) * speed * Time.deltaTime;

        //ayumu，移动范围
        if (newPos.y < -3.6 || newPos.y > 3.6)
        {
            newPos.y = transform.position.y;
        }
        if (newPos.x < -7 || newPos.x > 7)
        {
            newPos.x = transform.position.x;
        }
        transform.position = newPos;
    }

    //--------------------------子弹-----------------------------
    void Fire()
    {
        Transform bullet = Instantiate(prefabBullet, transform.position, Quaternion.identity);
    }

}
