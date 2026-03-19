using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class box : MonoBehaviour
{
    public float speed = 5;
    //public Transform prefabBOOM;
    public Transform prefabCannon;
    public Vector3 offset = new Vector3(0,0,0);//浮游炮位置偏移值
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(speed * Time.deltaTime, 0, 0);//移动
    }


    //------------------------------------与玩家碰撞时生成浮游炮------------------------------------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("ayumu"))
        {
            //爆炸动画
            //Instantiate(prefabBOOM, transform.position, Quaternion.identity);

            //生成浮游炮

            GameMode.Instance.AddScore(100000);

            GameObject ayumu = GameObject.FindGameObjectWithTag("Player");/*确定玩家位置*/

            Instantiate(prefabCannon, ayumu.transform.position + offset, Quaternion.identity);

            //销毁box进程
            Destroy(gameObject);
        }
    }

}
