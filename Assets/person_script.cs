using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class person_script : MonoBehaviour
{
    public bool friendly;
    public PhotonView view;
    public Rigidbody rb;
    public hp_script hp;
    public GameObject target;
    public bool following_closest;
    [HideInInspector] public Vector3 random_dir;

    void Start()
    {
        if (!view) view = GetComponent<PhotonView>();
        if (!rb) rb = GetComponent<Rigidbody>();
        if (!hp) hp = GetComponent<hp_script>();
        following_closest = false;

        find_closest();
        switch_modes();
    }

    // Update is called once per frame
    void Update()
    {
        if (view.IsMine || !PhotonNetwork.IsConnected)
        {
            movement();
        }

        if (hp.hp <= 0 || transform.position.y <= -10)
        {
            if (!PhotonNetwork.IsConnected) Destroy(gameObject);

            if (view.IsMine)
            {
                PhotonNetwork.Destroy(gameObject);
            }
        }
        find_closest();
    }


    public void switch_modes()
    {
        if (view.IsMine || !PhotonNetwork.IsConnected)
        {
            if (Random.Range(0, 3) >= 2)
            {
                following_closest = false;
                random_dir = new Vector3(Random.Range(-1, 1f), 0, Random.Range(-1, 1));
            }
            else
            {
                following_closest = true;
            }
        }
        Invoke("switch_modes", Random.Range(1, 20));
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.isStatic) return;

        Rigidbody otherRB = other.transform.GetComponentInParent<Rigidbody>();
        if (otherRB && otherRB.mass > rb.mass * 2 && Vector3.Magnitude(otherRB.velocity - rb.velocity) > 0)
        {
            float damage = 0.5f * otherRB.mass * Mathf.Pow(Vector3.Magnitude(otherRB.velocity - rb.velocity), 2);
            damage /= 10000;
            hp.take_damage((int)damage);
        }
    }


    public void movement()
    {
        if (following_closest && target)
        {
            transform.position += (target.transform.position - transform.position).normalized * 2 * Time.deltaTime;
            transform.LookAt(target.transform);
        }
        else
        {
            transform.position += (random_dir).normalized * 2 * Time.deltaTime;
            if (target)
            {
                transform.LookAt(target.transform);
            }
            else
            {
                if(random_dir!=Vector3.zero)transform.forward = random_dir;
            }
        }


        float yangle = transform.eulerAngles.y;
        transform.eulerAngles = new Vector3(0, yangle, 0);

        
    }

    public void find_closest()
    {
        if (view.IsMine || !PhotonNetwork.IsConnected)
        {
            List<tank_stats> targets = new List<tank_stats>();
            if (!friendly) targets = enable_controls.FRIENDLY_TANKS;
            if (friendly) targets = enable_controls.RED_TANKS;
            float closest_dist = 999999;

            for (int i = 0; i < targets.Count; i++)
            {
                if (Vector3.Distance(transform.position, targets[i].transform.position) < closest_dist)
                {
                    target = targets[i].gameObject;
                    closest_dist = Vector3.Distance(transform.position, targets[i].transform.position);
                }
            }
        }

        Invoke("find_closest", Random.Range(1, 10));
    }
}
