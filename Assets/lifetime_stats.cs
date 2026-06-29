using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class lifetime_stats : MonoBehaviour
{
    public Text text;
    void Start()
    {
        if (!text) text = GetComponent<Text>();

        text.text = "Total time in game: " + (int)AAA.total_time + "s\nDistance traveled: " + ((int)(AAA.total_distance/100))/10f + "km\nTotal damage: " + AAA.total_damage;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
