using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mainmen_cam : MonoBehaviour
{
    public float timer;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        transform.eulerAngles = new Vector3(0, Mathf.Sin(timer/15f) * 5, 0);
    }
}
