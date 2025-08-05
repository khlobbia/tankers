using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class reload_bars_script : MonoBehaviour
{
    [HideInInspector]public RectTransform rect;
    [HideInInspector] public float reload_time;
    void Start()
    {
        rect = GetComponent<RectTransform>();
        setTop(0);
    }

    // Update is called once per frame
    void Update()
    {
        if(rect.offsetMax.y < 0){
            setTop(rect.offsetMax.y + Time.deltaTime / reload_time * 2);
        } else {
            setTop(0);
        }
    }

    public void setTop(float topamt){
        rect.offsetMax = new Vector2(rect.offsetMax.x, topamt);
    }


    public void reload(float time){
        reload_time = time;
        setTop(-2);
    }
}
