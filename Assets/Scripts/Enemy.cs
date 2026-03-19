using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 7;
    public int point = 13;

    public Transform prefabBOOM;
    public Transform prefabNO;
    public Transform prefabFake;
    public Vector3 offset = new Vector3(0, 0, 0);
    public bool over = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
    
        //敌人出界时失败
        if(transform.position.x > 9f)
        {
            over = true;
            //Time.timeScale = 0f;
            StartCoroutine(Dying());
 
        }

    }
    //---------------------------------------游戏失败------------------------------------------
    IEnumerator Dying()
    {   
        //保留敌人外形
        Instantiate(prefabFake, transform.position, Quaternion.identity);
        Time.timeScale = 0f;//暂停动画
        Instantiate(prefabNO, transform.position + offset, Quaternion.identity);//生成sos
       
        //等待1.8秒
        yield return new WaitForSecondsRealtime(1.8f); 
        
        if (over == true)
           GameMode.Instance.GameOver();//弹出界面
        //销毁敌人进程
        Destroy(gameObject);
 

    }


    //--------------------------------碰撞到子弹后被销毁-----------------------------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("bullet"))
        {
            GameMode.Instance.AddScore(point);
            Instantiate(prefabBOOM, transform.position, Quaternion.identity);//生成boom动画
            Destroy(gameObject);
        }
    }
}
