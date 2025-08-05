using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class destructible_script : MonoBehaviour
{
    public float hp;
    public Rigidbody rb;
    [HideInInspector]public bool has_rb;

    private void Awake() {
        GetComponent<Collider>().enabled = false;
    }
    void Start()
    {
        hp = transform.localScale.x * transform.localScale.y * transform.localScale.z;
        Invoke("allow_destruction", Random.Range(0.1f, 1));
    }

    // Update is called once per frame
    void Update()
    {
        /*if(hp<=0){
            //Destroy(gameObject);
            try_give_rb();
        }*/
    }
    private void OnCollisionEnter(Collision other) {
        //try_give_rb();
    }

    public void allow_destruction(){
        GetComponent<Collider>().enabled = true;
    }

    public void try_give_rb(){
        if(has_rb)return;
        if(GetComponent<Rigidbody>()) return;

        rb = gameObject.AddComponent<Rigidbody>();
        rb.mass = hp;
        has_rb = true;
    }
}
