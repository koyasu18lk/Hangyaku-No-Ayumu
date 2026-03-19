using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cannon : MonoBehaviour
{
    public float speed = 5;
    public Transform prefabBullet;
    public float fireRate = 0.1f;
    public float nextFireTime = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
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

    //--------------------------------移动------------------------------------
    void move(float h, float v)
    {
        Vector3 newPos = transform.position + new Vector3(h, v, 0) * speed * Time.deltaTime;

        //浮游炮移动范围
        if (newPos.y < -5.35 || newPos.y > 1.85)
        {
            newPos.y = transform.position.y;
        }
        if (newPos.x < -6.75 || newPos.x > 7.25)
        {
            newPos.x = transform.position.x;
        }
        transform.position = newPos;
    }

    //--------------------------------子弹-----------------------------
    void Fire()
    {
        Transform bullet = Instantiate(prefabBullet, transform.position, Quaternion.identity);
    }

}
