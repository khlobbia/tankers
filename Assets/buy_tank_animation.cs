using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class buy_tank_animation : MonoBehaviour
{
    public Image img;
    public float opacity;
    void Start()
    {
        if (!img) img = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        opacity -= Time.deltaTime;
        img.color = new Color(1, 1, 1, opacity);
        
        if (opacity <= 0)
        {
            gameObject.SetActive(false);
        }
    }
    private void OnEnable()
    {
        img.color = Color.white;
        opacity = 1;
    }
}
