using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ACHIEVEMENTS : MonoBehaviour
{
    public static Achievement ach_cart;
    public static Achievement ach_drive;
    public static Achievement ach_tanks;
    public static Achievement ach_infantry;
    public static Achievement[] achievements;
    public planes_available planeman;


    void Start()
    {
        if(ach_cart==null)ach_cart = new Achievement(AAA.ach_cart, 180, 180, 30);
        if(ach_drive==null)ach_drive = new Achievement(AAA.ach_drive, 6000, 6000, 1000);
        if(ach_tanks==null)ach_tanks = new Achievement(AAA.ach_tanks, 5, 5, 2);
        if(ach_infantry==null)ach_infantry = new Achievement(AAA.ach_infantry, 15, 15, 3);
        achievements = new Achievement[]{ach_cart, ach_drive, ach_tanks, ach_infantry};

        if(SceneManager.GetActiveScene().name=="join room")
        {
            for(int i = 0; i < achievements.Length; i++)
            {
                achievements[i].tracked_progress = achievements[i].current_progress;
                achievements[i].tracked_goal = achievements[i].current_goal;
                //print(achievements[i].tracked_progress);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        ach_cart.current_progress = AAA.ach_cart;
        ach_drive.current_progress = AAA.ach_drive;
        ach_tanks.current_progress = AAA.ach_tanks;
        ach_infantry.current_progress = AAA.ach_infantry;

        for(int i = 0; i < achievements.Length; i++)
        {
            if (achievements[i].current_progress >= achievements[i].current_goal)
            {
                achievements[i].update_level();
                AAA.coins++;
                if(Random.Range(0, 4)==0) planeman.GIVE(); //planes_available script calls AAA.write_data()
                AAA.write_data();
                print("DID ACHIEVEMENT");
            }
        }
    }
}

public class Achievement
{
    public float tracked_progress=0;//not updated on read/write data, only updated after game ends. It is to track how much progress the player had before playing a round, that way, the animation at the end of the game can start at this value and move up to the current/new progress.
    public float tracked_goal=0;//same as tracked_progress

    public float current_progress;
    public float current_goal;
    public float level;

    public float starting_goal;
    public float goal_increment;
    public float goal_increment_increment;

    public Achievement(float cp=0,  float sg=0, float gi=0, float gii=0)
    {
        current_progress = cp;
        starting_goal = sg;
        goal_increment = gi;
        goal_increment_increment = gii;
        update_level();
    }
    public void update_level()//first update the current_progress and increment and stuff, then call this method to automatically setup the level and current_goal
    {
        level = 1;
        current_goal = starting_goal;

        while(current_progress >= current_goal)
        {
            level ++;
            current_goal += goal_increment + goal_increment_increment * (level-1);
        }
        Debug.Log("level: "+level);
    }
}