using System.Collections;
using System.Collections.Generic;
//using UnityEditor.PackageManager;
using UnityEngine;

public class coin_giver : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (AAA.playing && !AAA.GAMEOVER && AAA.SCORE > 0)
        {
            AAA.time_til_coin -= Time.deltaTime;
            AAA.total_time += Time.deltaTime;
        }
        if (AAA.time_til_coin <= 0)
        {
            AAA.level++;
            //7 minutes base drop time, plus 30 seconds for each drop received before. (max of 9 minutes)
            AAA.time_til_coin = Mathf.Min(7 * 60 + AAA.level * 30, 9 * 60);
            AAA.coins++;
            AAA.coin_message = 1;
            AAA.write_data();
            print("got coin");
        }
    }
}
