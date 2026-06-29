using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class person_script : MonoBehaviour
{
    public bool friendly;
    public int type = 0; //0 for normal rndom movement, 1 for going towards cart
    public PhotonView view;
    public Rigidbody rb;
    public hp_script hp;
    public GameObject target;
    public bool following_closest;
    [HideInInspector] public Vector3 random_dir;

    void Start()
    {
        if(friendly && Random.Range(0, 4) > 0) type = 1;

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
            if (type == 1 && Random.Range(0, 10) > 0)
            {
                following_closest = false;
                random_dir = (cart_script.CARTPOS - transform.position + new Vector3(Random.Range(-10, 10f), 0, Random.Range(-10f, 10))).normalized;
            }
        }
        Invoke("switch_modes", Random.Range(1, 20));
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.isStatic) return;
        if (PhotonNetwork.IsConnected && !view.IsMine) return;
        if(other.transform.GetComponentInParent<cart_script>()) return;

        Rigidbody otherRB = other.transform.GetComponentInParent<Rigidbody>();
        if (otherRB && otherRB.mass > rb.mass * 2 && Vector3.Magnitude(otherRB.velocity - rb.velocity) > 0)
        {
            float damage = 0.5f * otherRB.mass * Mathf.Pow(Vector3.Magnitude(otherRB.velocity - rb.velocity), 2);
            damage /= 10000;
            hp.take_damage((int)damage);
            if(hp.hp<=0) AAA.ach_infantry++;//if you ran over and killed the infantry, achievement_infantry++ for coin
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


            //now look for infantry targets
            person_script[] targets2 = enable_controls.ALL_PEOPLE;

            for(int i = 0; i < targets2.Length; i++)
            {
                if (targets2[i] && friendly != targets2[i].friendly && Vector3.Distance(transform.position, targets2[i].transform.position) < closest_dist)
                {
                    target = targets2[i].gameObject;
                    closest_dist = Vector3.Distance(transform.position, targets2[i].transform.position);
                }
            }
        }

        Invoke("find_closest", Random.Range(1, 6));
    }
}
