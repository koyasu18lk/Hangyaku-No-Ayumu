using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnerBox : MonoBehaviour
{
    public Transform prefabB;
    public float BoxGap = 10f;
    public float gapB = 0.5f;
    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return new WaitForSeconds(gapB);//首次生成时等待gapB时间
        StartCoroutine(LogicB());
    }


    //--------------------------box生成------------------------------
    IEnumerator LogicB()
    {
        while (true)
        {
            //随机生成box位置
            Transform trans = Instantiate(prefabB);
            float y = Random.Range(-3.5f, 3.5f);
            trans.position = new Vector3(-13f, y, 0);
            
            //按随机时间间隔生成box
            yield return new WaitForSeconds(BoxGap);

        }
    }
}

