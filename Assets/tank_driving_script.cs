using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Unity.VisualScripting.Antlr3.Runtime.Misc;

public class tank_driving_script : MonoBehaviour
{
    public bool bot;
    [HideInInspector] public tank_stats stats;
    public gun_script GUNNER_CTRLS;
    public PhotonView tank_view;

    [HideInInspector] public float max_speed;
    [HideInInspector] public float acc;
    [HideInInspector] public float traverse_speed;
    [HideInInspector] public float tracks_offset_speed;
    public Vector3 vel;
    [HideInInspector] public Rigidbody rb;

    [HideInInspector] public int forward_input;
    [HideInInspector] public int side_input;
    [HideInInspector] public bool flipped_over;//if y component of transform.up is less than 0 then don't allow movement
    [HideInInspector] public bool orienting;//if true then dont allow movement, tank is still re-flipping and has a cooldown before driving again.
    [HideInInspector] public Vector3 float_pos;
    [HideInInspector] public Quaternion float_rot;



    public Material track_mat;
    [HideInInspector] public Material right_track_mat;
    [HideInInspector] public Material left_track_mat;
    public MeshRenderer[] track_right;
    public MeshRenderer[] track_left;
    [HideInInspector] public float offset_right;
    [HideInInspector] public float offset_left;

    public GameObject press_r_image;

    [HideInInspector] public cart_script cart;

    [HideInInspector] public float spin_out;



    private void Awake()
    {
        stats = GetComponentInParent<tank_stats>();
    }
    private void OnEnable()
    {
        if (!cart) cart = GameObject.FindObjectOfType<cart_script>();
        orienting = false;
        if (rb) rb.useGravity = true;

        //  if(stats.nest) stats.transform.forward = cart.transform.position - transform.position;

        if (bot) return;

        if (tank_view)
        {
            tank_view.RequestOwnership();
        }
        else if (stats)
        {
            stats.view.RequestOwnership();
        }
    }

    void Start()
    {
        vel = Vector3.zero;
        stats = GetComponentInParent<tank_stats>();
        max_speed = stats.max_speed;
        acc = stats.acc;
        traverse_speed = stats.traverse_speed;
        spin_out = 0;


        if (!rb) rb = GetComponentInParent<Rigidbody>();

        right_track_mat = new Material(track_mat);
        left_track_mat = new Material(track_mat);

        for (int i = 0; i < track_right.Length; i++)
        {
            track_right[i].material = right_track_mat;
            track_left[i].material = left_track_mat;
        }
        tracks_offset_speed = 1;
    }

    // Update is called once per frame
    void Update()
    {
        flipped_over = stats.transform.up.y < 0;
        get_inputs();
        movement();
        movement_anims();
        reorient();
        do_spinning_out();

        give_points_for_cart();
        add_total_distance();

        if (Input.GetKeyDown(KeyCode.T)) spin_out = Random.Range(2f, 5);
    }

    public void get_inputs()
    {
        if (bot) return;

        forward_input = 0;
        if (Input.GetKey(KeyCode.W))
        {
            forward_input++;
        }
        if (Input.GetKey(KeyCode.S))
        {
            forward_input--;
        }

        side_input = 0;
        if (Input.GetKey(KeyCode.D))
        {
            side_input++;
        }
        if (Input.GetKey(KeyCode.A))
        {
            side_input--;
        }

        if (flipped_over || orienting) { forward_input = 0; side_input = 0; }
    }

    public void movement()
    {
        if(stats.nest) return;
        if (flipped_over || orienting) { forward_input = 0; side_input = 0; }
        //vel = rb.velocity;
        //vel.y = 0;

        float acc_mult = 1;
        if (vel.magnitude < 0.1f) acc_mult = 4;//faster acceleration for low speeds



        //if(forward_input==0)
        vel -= (vel - vel + vel.normalized * acc) * Time.deltaTime;
        if (vel.magnitude < 0.1f) vel = Vector3.zero;
        vel += stats.transform.forward * acc * Time.deltaTime * forward_input * acc_mult * 2;
        if (vel.magnitude > max_speed) vel = vel.normalized * max_speed;

        //vel.y = rb.velocity.y;
        //rb.velocity = vel;
        //transform.position  += forward_input * transform.forward * Time.deltaTime * max_speed;//
        stats.transform.position += vel * Time.deltaTime;






        Vector3 newrot = stats.transform.rotation.eulerAngles;
        float turn_mult = 1;

        if (forward_input >= 0)
        {
            //moving forwards
            turn_mult = 1;

            if (forward_input != 0 && side_input != 0)
            {
                turn_mult = Mathf.Pow(vel.magnitude / max_speed, .75f) * 2;
                vel -= vel * Time.deltaTime / 2;
                //turn_mult = 2;//
                //rb.velocity = vel;
            }
        }
        else
        {
            //moving backwards
            turn_mult = -1;
        }
        //straightening out velocity when moving forward, less sliding sideways
        if (forward_input != -1) vel = Vector3.Lerp(vel, stats.transform.forward * vel.magnitude, Time.deltaTime * 2);

        newrot.y += turn_mult * traverse_speed * Time.deltaTime * side_input;
        stats.transform.rotation = Quaternion.Euler(newrot);



        if (side_input != 0 && GUNNER_CTRLS) GUNNER_CTRLS.unjitter_cam();
    }

    public void do_spinning_out()
    {
        if (stats.bot) return;
        if (stats.nest) return;
        if (spin_out <= 0) return;

        spin_out -= Time.deltaTime;
        Vector3 newrot = stats.transform.localEulerAngles;
        newrot.y -= 360 * Time.deltaTime;
        stats.transform.localEulerAngles = newrot;

        //vel -= vel * 1f * Time.deltaTime;
    }






    public void movement_anims()
    {

        switch (forward_input)
        {
            case 1:
                if (side_input != 1)
                {
                    offset_right += Time.deltaTime * tracks_offset_speed;
                }
                if (side_input != -1)
                {
                    offset_left += Time.deltaTime * tracks_offset_speed;
                }
                break;
            case 0:
                if (side_input == 1)
                {
                    offset_right -= Time.deltaTime * tracks_offset_speed;
                    offset_left += Time.deltaTime * tracks_offset_speed;
                }
                if (side_input == -1)
                {
                    offset_right += Time.deltaTime * tracks_offset_speed;
                    offset_left -= Time.deltaTime * tracks_offset_speed;
                }
                break;
            case -1:
                if (side_input != 1)
                {
                    offset_right -= Time.deltaTime * tracks_offset_speed;
                }
                if (side_input != -1)
                {
                    offset_left -= Time.deltaTime * tracks_offset_speed;
                }
                break;
        }

        right_track_mat.mainTextureOffset = new Vector2(0, offset_right);
        left_track_mat.mainTextureOffset = new Vector2(0, offset_left);

    }

    public void reorient()
    {

        if (flipped_over)
        {
            if (press_r_image) press_r_image.SetActive(true);
        }
        else
        {
            if (press_r_image) press_r_image.SetActive(false);
        }

        if (orienting)
        {
            stats.transform.position = Vector3.Lerp(stats.transform.position, float_pos, Time.deltaTime * 2);
            //stats.transform.forward = Vector3.Lerp(stats.transform.forward, float_rot, Time.deltaTime*2);
            rb.useGravity = false;
            rb.angularVelocity = Vector3.zero;
        }

        if (orienting || !Input.GetKeyDown(KeyCode.R) || bot) return;

        start_reorienting();
    }
    public void start_reorienting()
    {
        //activate reorientation
        if (orienting) return;

        float_pos = stats.transform.position;
        float_pos.y += 2;
        stats.transform.forward = stats.transform.forward;

        orienting = true;
        Invoke("finish_reorienting", 1);
    }
    public void finish_reorienting()
    {
        orienting = false;
        rb.useGravity = true;
    }


    public void give_points_for_cart()
    {
        if (bot) return;
        if (!cart) return;

        if (cart.touching && Vector3.Distance(cart.transform.position, transform.position) < 20)
        {
            AAA.SCORE += 0.55f * Time.deltaTime;
            AAA.ach_cart += Time.deltaTime;
        }
    }


    public void add_total_distance()
    {
        if (bot) return;
        float spd = rb.velocity.magnitude;
        AAA.total_distance += spd;

        //print(AAA.total_distance);
    }
}
