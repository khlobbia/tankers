using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class smoke_script : MonoBehaviour
{
    [HideInInspector]public float current_alpha;
    [HideInInspector]public float size_mult;
    [HideInInspector] public SpriteRenderer costume;
    [HideInInspector]public float og_size;

    void Start()
    {
        if(og_size==0)og_size = 0.1f;
        transform.parent = null;
        costume = GetComponent<SpriteRenderer>();
        size_mult = 1;
        current_alpha = 0.5f;
        transform.localScale = Vector3.one * og_size;
        //transform.LookAt(Camera.main.transform.position);
        //transform.position = transform.position + transform.forward;

        Invoke("die", 1);
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Camera.main.transform.position);

        //fade faster for the first 0.5 secs, fade slower for last 0.5 secs
        if(current_alpha > 0.5f){
            current_alpha -= Time.deltaTime * 1.5f;
        } else {
            current_alpha -= Time.deltaTime * 0.5f;
        }
        costume.color = new Color(1, 1, 1, current_alpha);

        size_mult += 9 * Time.deltaTime;
        transform.localScale = Vector3.one * og_size * size_mult;
    }

    public void die(){
        Destroy(gameObject);
    }
}
