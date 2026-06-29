using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class techtree_selection_script : MonoBehaviour
{

    public bool looking;
    public Vector3 to_pos;
    public Quaternion to_rot;
    public int to_size;
    public techtree_stats_script le_stats;

    void Start()
    {
        if (!le_stats) le_stats = FindAnyObjectByType<techtree_stats_script>();
        usual_size();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, to_pos, Time.deltaTime * 5);
        transform.rotation = Quaternion.Lerp(transform.rotation, to_rot, Time.deltaTime * 4);
        Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, to_size, Time.deltaTime * 7);
    }
    public void usual_size()
    {
        looking = false;
        /*transform.position = new Vector3(40, 31, 11);
        transform.rotation = Quaternion.Euler(30, -40, 0);*/
        to_pos = new Vector3(40, 31, 11);
        to_rot = Quaternion.Euler(30, -40, 0);
        to_size = 25;
        le_stats.showhide_stats(null);
        techtree_spawn_tanks.enabledisable_all_tank_button(true);
    }
    public void zoom_to_tank(tank_stats stats)
    {
        looking = true;
        transform.position = stats.transform.position;
        transform.rotation = Quaternion.Euler(30, -150, 0);
        transform.position -= transform.forward * 8;
        transform.position += transform.right * 3;

        to_pos = transform.position;
        to_rot = transform.rotation;
        transform.position = new Vector3(40, 31, 11);
        transform.localEulerAngles = new Vector3(30, -40, 0);

        to_size = 4;

        le_stats.showhide_stats(stats);
        techtree_spawn_tanks.enabledisable_all_tank_button(false);
    }

    public void back()
    {
        if (looking)
        {
            usual_size();
        }
        else
        {
            SceneManager.LoadScene("join room");
        }
    }
}
