using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class date_tracker : MonoBehaviour
{
    public int month;
    public int day;
    void Start()
    {
        month = System.DateTime.Now.Month;
        day = System.DateTime.Now.Day;
        string to_receive = "";

        if (month == 2 && day >= 14 && day <= 21)
        {
            to_receive = "le triangle L";
            if (!AAA.owned_tanks.Contains(to_receive))
            {
                AAA.owned_tanks.Add(to_receive);
                AAA.write_data();
                MESSAGES.WRITE("You received " + to_receive + "!");
            }
        }

        if (month == 12 && day >= 20 && day <= 31)
        {
            to_receive = "le slowster";
            if (!AAA.owned_tanks.Contains(to_receive))
            {
                AAA.owned_tanks.Add(to_receive);
                AAA.write_data();
                MESSAGES.WRITE("You received " + to_receive + "!");
            }
        }

        if (month == 10 && day >= 24 && day <= 31)
        {
            to_receive = "Batchat";
            if (!AAA.owned_tanks.Contains(to_receive))
            {
                AAA.owned_tanks.Add(to_receive);
                AAA.write_data();
                MESSAGES.WRITE("You received " + to_receive + "!");
            }
        }

        if (month == 7 && day >= 1 && day <= 7)
        {
            to_receive = "Big Boomer";
            if (!AAA.owned_tanks.Contains(to_receive))
            {
                AAA.owned_tanks.Add(to_receive);
                AAA.write_data();
                MESSAGES.WRITE("You received " + to_receive + "!");
            }
        }

        if (month == 11 && day >= 20 && day <= 27)
        {
            to_receive = "Turtle";
            if (!AAA.owned_tanks.Contains(to_receive))
            {
                AAA.owned_tanks.Add(to_receive);
                AAA.write_data();
                MESSAGES.WRITE("You received " + to_receive + "!");
            }
        }
        
        if (month == 5 && day >= 1 && day <= 7)
        {
            to_receive = "Mk.I TD";
            if (!AAA.owned_tanks.Contains(to_receive))
            {
                AAA.owned_tanks.Add(to_receive);
                AAA.write_data();
                MESSAGES.WRITE("You received "+to_receive+"!");
            }
        }
    }
}
