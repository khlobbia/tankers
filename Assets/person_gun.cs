using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class person_gun : MonoBehaviour
{
    public int max_range;
    public GameObject shot_loc;
    public GameObject bullet;
    public person_script person;
    public AudioSource sound;
    [HideInInspector] public enable_controls enbl;
    void Start()
    {
        if (!person) person = GetComponent<person_script>();
        if (!sound) sound = GetComponent<AudioSource>();
        enbl = GameObject.FindAnyObjectByType<enable_controls>();
        try_fire();
        max_range = 250; //100 for fog
    }

    // Update is called once per frame
    void Update()
    {
        if (person.target)
        {
            shot_loc.transform.LookAt(person.target.transform);
        }
        else
        {
            shot_loc.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }

        if (AAA.weather==1 || AAA.weather==2)
        {
            max_range = 150;
        }
        else
        {
            max_range = 250;
        }
    }


    public void fire()
    {
        sound.volume = AAA.sfx_vol;
        sound.Play();
        enbl.view.RPC("PLAY_SOUND", RpcTarget.Others, sound.clip.name, transform.position.x, transform.position.y, transform.position.z, (int)sound.minDistance, false);

        GameObject new_fake_bullet = PhotonNetwork.Instantiate("bullet fake", shot_loc.transform.position, shot_loc.transform.rotation);


        GameObject new_bullet = Instantiate(bullet, shot_loc.transform.position, shot_loc.transform.rotation);

        /*new_bullet.transform.position = shot_loc.transform.position;
        new_bullet.transform.forward = shot_loc.transform.forward;*/
        new_bullet.transform.Rotate(new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f),Random.Range(-1f, 1f)));

        bullet_script new_bullet_script = new_bullet.GetComponent<bullet_script>();
        new_bullet_script.trail_size = 0.03f;
        new_bullet_script.damage = 3;
        new_bullet_script.pen = 3;
        new_bullet_script.shooter = person.view.ViewID;
        if(!PhotonNetwork.IsConnected) new_bullet_script.tank_shooter = person.gameObject;
        new_bullet_script.isFake = false;
    }


    public void try_fire()
    {
        if ((person.view.IsMine || !PhotonNetwork.IsConnected) && person.target && Vector3.Distance(transform.position, person.target.transform.position) < 250)
        {
            shot_loc.transform.forward = person.target.transform.position - shot_loc.transform.position; 
            RaycastHit hit;
            bool didHit = Physics.Raycast(shot_loc.transform.position, shot_loc.transform.forward, out hit, 100f);
            if (didHit)
            {
                armor shooting_armor = hit.transform.GetComponent<armor>();
                tank_stats shooting_tank = hit.transform.GetComponentInParent<tank_stats>();
                person_script shooting_person = hit.transform.GetComponentInParent<person_script>();

                if (shooting_tank && shooting_tank.enemy == person.friendly)
                {
                    fire();
                }
                else if(shooting_person && shooting_person.friendly != person.friendly)
                {
                    fire();
                }
                else if (shooting_armor)
                {
                    //print(gameObject.name+"cannot shooting: "+shooting_armor.gameObject.name);
                }
            }
        }

        Invoke("try_fire", Random.Range(2.0f, 4));
        //Invoke("try_fire", 1);
    }
}
