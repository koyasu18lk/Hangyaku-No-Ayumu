using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleyDestroy : MonoBehaviour
{
    public float time = 1.5f;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("Remove", time);
    }

    void Remove()
    {
        Destroy(gameObject);
    }

}