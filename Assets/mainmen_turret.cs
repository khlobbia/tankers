using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mainmen_turret : MonoBehaviour
{
    public float angle1;
    public float angle2;
    public float timer = 0;
    public bool turned;
    void Start()
    {
        timer = 3;
        angle1 = -52.52f;
        angle2 = 22.7f;
        Invoke("turn_turret", Random.Range(3, 30));
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (turned)
        {
            transform.localEulerAngles = new Vector3(0, Mathf.Lerp(angle1, angle2, timer/ 2.25f), 0);
        }
        else
        {
            transform.localEulerAngles = new Vector3(0, Mathf.Lerp(angle2, angle1, timer/ 2.25f), 0);
        }
    }

    public void turn_turret()
    {
        timer = 0;
        turned = true;
        Invoke("turn_back", 3);
    }
    public void turn_back()
    {
        timer = 0;
        turned = false;
        Invoke("turn_turret", Random.Range(3, 30));
    }
}
