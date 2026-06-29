using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class techtree_spawn_tanks : MonoBehaviour
{
    public string[] TO_SPAWN;
    public int z_seperation;
    public float x_seperation;
    public GameObject tank_select_button;
    public GameObject main_canvas;
    public static List<GameObject> tank_buttons;
    void Start()
    {
        z_seperation = 20;
        x_seperation = 8;
        tank_buttons = new List<GameObject>();

        for (int i = 0; i < TO_SPAWN.Length; i++)
        {
            GameObject new_tank = Instantiate(Resources.Load<GameObject>("TANKS/" + TO_SPAWN[i]));
            tank_stats new_stats = new_tank.GetComponent<tank_stats>();
            Destroy(new_tank.GetComponentInChildren<tank_label_ui>().gameObject);

            if (new_stats.tier == -1 && !AAA.owned_tanks.Contains(TO_SPAWN[i]))
            {
                Destroy(new_tank);
            }
            else
            {
                Vector3 pos = Vector3.zero;
                pos.y = 1.5f;
                if (TO_SPAWN[i] == "Mk.Light")
                {
                    pos = new Vector3(0, 1.5f, 15);
                }
                else
                {
                    pos.z = z_seperation * (new_stats.tier + 1);

                    switch (new_stats.type)
                    {
                        case 0:
                            pos.x = -x_seperation * 2;
                            break;
                        case 1:
                            pos.x = -x_seperation * 1;
                            break;
                        case 3:
                            pos.x = x_seperation * 0;
                            break;
                        case 4:
                            pos.x = x_seperation * 1;
                            break;
                        case 2:
                            pos.x = x_seperation * 2;
                            break;
                    }

                    if (new_stats.tier == -1)
                    {
                        pos.x = x_seperation * 3.5f;
                        pos.z = z_seperation * (new_stats.type+1)*0.75f;
                    }
                }

                new_tank.transform.position = pos;


                GameObject new_button = Instantiate(tank_select_button, main_canvas.transform);
                new_button.GetComponent<techtree_button_script>().assigned_stats = new_stats;
                tank_buttons.Add(new_button);
            }

            
        }

    }

    // Update is called once per frame
    void Update()
    {

    }
    public static void enabledisable_all_tank_button(bool enabledisable)
    {
        if (tank_buttons==null || tank_buttons.Count == 0) return;
        foreach (GameObject looking_button in tank_buttons)
        {
            if(looking_button)looking_button.SetActive(enabledisable);
        }
   }
}
