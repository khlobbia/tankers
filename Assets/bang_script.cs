using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bang_script : MonoBehaviour
{
    [HideInInspector]public float size;
    [HideInInspector]public float bullet_size; //modify this instead, if shooting out of a gun
    [HideInInspector]public float current_mult;
    [HideInInspector]public float angle;
    [HideInInspector]public float current_alpha;
    [HideInInspector]public SpriteRenderer costume;
    public GameObject smoke;
    void Start()
    {
        current_alpha = 1;
        costume = GetComponent<SpriteRenderer>();
        angle = Random.Range(0, 360);
        current_mult = 1;
        transform.localScale = Vector3.one * size ;
        if(bullet_size>0) {transform.localScale = Vector3.one * bullet_size; size = bullet_size;}
        GameObject new_smoke = Instantiate(smoke, transform.position, transform.rotation);
        new_smoke.GetComponent<smoke_script>().og_size = size;
        transform.position += new Vector3(Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f));

        if(bullet_size>0){
            Invoke("disappear", 0.5f);
        } else{
            Invoke("disappear", 3f);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Camera.main.transform.position);
        //transform.Rotate(transform.forward, angle);

        if(bullet_size>0){
            current_mult += 99 * Time.deltaTime * 2;//grow to 30 times size if gun/bullet explosion
            current_alpha -= Time.deltaTime * 2;
        }else{
            current_mult += 2 * Time.deltaTime /3;//grow to triple size if normal explosion
            current_alpha -= Time.deltaTime / 3;
        }
        transform.localScale = size * current_mult * Vector3.one;

        
        costume.color = new Color(1, 1, 1, current_alpha);
    }
    public void disappear(){
        Destroy(gameObject);
    }
}
