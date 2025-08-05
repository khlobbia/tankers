using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class person_gun : MonoBehaviour
{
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

    }


    public void fire()
    {
        sound.Play();
        enbl.view.RPC("PLAY_SOUND", RpcTarget.Others, sound.clip.name, transform.position.x, transform.position.y, transform.position.z, (int)sound.minDistance, false);

        GameObject new_fake_bullet = PhotonNetwork.Instantiate("bullet fake", shot_loc.transform.position, shot_loc.transform.rotation);


        GameObject new_bullet = Instantiate(bullet, shot_loc.transform.position, shot_loc.transform.rotation);

        /*new_bullet.transform.position = shot_loc.transform.position;
        new_bullet.transform.forward = shot_loc.transform.forward;*/
        new_bullet.transform.Rotate(new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f),Random.Range(-1f, 1f)));
        new_bullet.GetComponent<bullet_script>().trail_size = 0.05f;
        new_bullet.GetComponent<bullet_script>().damage = 3;
        new_bullet.GetComponent<bullet_script>().pen = 3;
        new_bullet.GetComponent<bullet_script>().isFake = false;
    }


    public void try_fire()
    {
        if ((person.view.IsMine || !PhotonNetwork.IsConnected) && person.target)
        {
            shot_loc.transform.forward = person.target.transform.position - shot_loc.transform.position; 
            RaycastHit hit;
            bool didHit = Physics.Raycast(shot_loc.transform.position, shot_loc.transform.forward, out hit, 100f);
            if (didHit && (hit.transform.GetComponent<armor>() || hit.transform.GetComponentInParent<tank_stats>()))
            {
                fire();
            }
        }

        Invoke("try_fire", Random.Range(2.5f, 4));
        //Invoke("try_fire", 1);
    }
}
