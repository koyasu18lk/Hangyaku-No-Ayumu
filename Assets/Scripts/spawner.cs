using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawner : MonoBehaviour
{
    public Transform prefab;
    public float timeGap = 1f;
    public float gap = 0.5f;
    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return new WaitForSeconds(gap);//首次生成时等待gap时间
        StartCoroutine(Logic());
    }


    //-------------------------------定义刷怪点----------------------------
    IEnumerator Logic()
    {
        while(true)
        {
            //随机生成怪物位置
            Transform trans = Instantiate(prefab);
            float y = Random.Range(-3.5f, 3.5f);
            trans.position = new Vector3(-10f, y, 0);
            //按随机时间间隔生成怪物
            float RandomGap = Random.Range(0.1f, timeGap);
            yield return new WaitForSeconds(RandomGap);

        }  
    }
}
