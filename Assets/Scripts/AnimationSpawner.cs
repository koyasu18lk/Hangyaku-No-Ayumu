using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationSpawner : MonoBehaviour
{
    public GameObject SpawnerA;
    public float SpawnTime = 0.2f;
    public Vector3 PositionA; 

    void Start()
    {
        Invoke("SpawnAnimation",SpawnTime);//生成气泡，并在后续时间后消失
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnAnimation()
    {
        Instantiate(SpawnerA, PositionA, Quaternion.identity);
        Debug.Log("动画生成位置：" + PositionA);
    }
}
