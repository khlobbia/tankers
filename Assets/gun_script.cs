using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon.StructWrapping;
using UnityEngine;
using Photon.Pun;
using Unity.VisualScripting;
using JetBrains.Annotations;
using Unity.VisualScripting.Antlr3.Runtime.Misc;

public class gun_script : MonoBehaviour
{
    [HideInInspector]public int viewid; //view id for entire tank/person
    private enable_controls enbl_ctrls;
    public bool bot;

    public PhotonView[] turret_views;//the views required to take control and sync the turret movement to everyone else
    [HideInInspector] public Vector3 AIM_AT;
    public float damage;
    public float pen;
    public int shots_per_burst;
    public float pellet_cooldown;
    public float reload_time;
    public float inaccuracy;
    public float max_inaccuracy;//extra inaccurate gun when moving arond the turret
    public float aim_time; //how long it takes to return from max inaccuracy to normal.
    public float bullet_size;
    public float recoil_amt;
    public float zoom;
    [HideInInspector] public bool cooled_down;
    [HideInInspector] public bool released_trigger;
    [HideInInspector]public float current_inaccuracy;

    public GameObject shot_loc;
    public GameObject bullet;
    public AudioSource sound;
    public GameObject sight_loc;
        private Vector3 og_pos; //the sight_loc object is used as reference for this (gun camera) to reposition back to the gunner sights position. but some tanks don't have a sight_loc, as this (gun cam) is intended to stay in one position of the tank the entire time. The problem is, this (gun cam) can jump around when doing raycasts so it still needs a reference location to go back to. Just set the sight_loc variable to this (gun cam) to automatically have this og_pos variable initialized.
        private bool using_ogpos;
    public crosshair_ui crosshair;
    public Camera guncam;
    [HideInInspector] public float ogfov;
    [HideInInspector]public float scope_sens;
    [HideInInspector]public int cam_distance;
    [HideInInspector]public float cam_height;
    [HideInInspector]public bool ignore_cam_raycast;
    public GameObject scope_vignette;
    public reload_bars_script reload_bars;
    public reload_text_script reload_text;
    public GameObject bang;





    //aiming
    public GameObject obj_horizontal;//turret/elevation game objects, the things that get rotated
    public GameObject obj_vertical;
    public bool require_rmb_to_aim;
    [HideInInspector]public float angleInDegrees;//the direction the camera is pointing
    [HideInInspector]public float updown;
    public float camangle;public float camupdown;
    public float side_bounds;
    public float vertical_bounds;
    public float horizontal_traverse;//degrees per sec
    public float vertical_traverse;//degrees per sec
    public bool local_cam_aim;//whether or not the player's camera is rotated by the tank/turret rotation. disable if turret tank. enable if machine gunner.
    //public bool disable_mouse;
    public bool third_person_view;
    [HideInInspector] public bool azimuth_and_elevation_same_obj;
    [HideInInspector]public float current_recoil;
    [HideInInspector]public bool to_right;//turn the turret rightwards (false if turning it left is closer)






private void Awake() {
    viewid = -1;
    viewid = GetComponentInParent<tank_stats>().view.ViewID;
    if(!GetComponentInParent<tank_stats>()) viewid = GetComponentInParent<person_script>().view.ViewID;


    AIM_AT = transform.position + transform.forward;
    enbl_ctrls = GameObject.FindObjectOfType<enable_controls>();
    if(bot)return;

    ogfov = 60;
    if(guncam)ogfov = guncam.fieldOfView;
    using_ogpos = false;
    if(sight_loc==gameObject){ og_pos = transform.localPosition;using_ogpos = true;} 
}
private void OnEnable() {
    if(bot) return;

    guncam.fieldOfView = ogfov;
    scope_sens = 1;
    scope_vignette.SetActive(false);
    current_recoil = 0;
    cam_distance = GetComponentInParent<tank_stats>().custom_cam_distance;
    cam_height = GetComponentInParent<tank_stats>().custom_cam_height;
    ignore_cam_raycast = GetComponentInParent<tank_stats>().ignore_camera_obstruction;
    for(int i = 0; i < turret_views.Length; i++){
        if(turret_views[i])turret_views[i].RequestOwnership();
    }
    if(!require_rmb_to_aim) Cursor.lockState = CursorLockMode.Locked;
}

    void Start()
    {
        /*
        shots_per_burst = 10;
        pellet_cooldown = 0.05f;
        burst_cooldown = 0.6f;
        inaccuracy = 3;
        */
        if(!bot){
            if(!crosshair)crosshair = GetComponentInChildren<crosshair_ui>();
            if(!guncam) guncam  = GetComponent<Camera>();
            guncam.fieldOfView = ogfov;
        }
        cooled_down = true;
        released_trigger = true;
        updown = 0;
        angleInDegrees = 0;

        azimuth_and_elevation_same_obj = obj_vertical == obj_horizontal;
        
    }

    // Update is called once per frame
    void Update()
    {
        firing();
        check_release_trigger();
        aim();
        //aim2();
        zoominout();
        dispersion();

        toggle_mouse();
    }
    public void toggle_mouse(){
        if(bot)return;
        if(require_rmb_to_aim) return;

        if(Input.GetKeyDown(KeyCode.Escape)){
            Cursor.lockState = CursorLockMode.None;
        }
        if((Input.GetKeyDown(KeyCode.Mouse0)||Input.GetKeyDown(KeyCode.Mouse1)) && !settings_script.settings_active && !objectives_menu.objectives_menu_active){
            Cursor.lockState = CursorLockMode.Locked;
        }
    }


    public void firing()
    {
        if(bot)return;
        if(!released_trigger) return;

        if(Input.GetKey(KeyCode.Mouse0)){
            fire();
            
        }
    }
    public void fire()
    {
        if(!cooled_down)return;

        Invoke("cool_down", reload_time);
        cooled_down = false;
        released_trigger = false;
        sound.volume = AAA.sfx_vol;
        sound.Play();
        enbl_ctrls.view.RPC("PLAY_SOUND", RpcTarget.Others, sound.clip.name, transform.position.x, transform.position.y, transform.position.z, (int)sound.minDistance, false);
        if(reload_bars)reload_bars.reload(reload_time);
        if(reload_text)reload_text.reload(reload_time);


        //"fake" bullet spawned on other players' screens, doesn't show on shooter's client side.
        GameObject new_bullet = PhotonNetwork.Instantiate("bullet fake", shot_loc.transform.position, shot_loc.transform.rotation);

        for(int i = 0; i < shots_per_burst; i++){
            Invoke("spawn_bullet", i * pellet_cooldown);
        }
    }

    public void spawn_bullet(){

        GameObject new_bullet = Instantiate(bullet, shot_loc.transform.position, shot_loc.transform.rotation, shot_loc.transform);
        
        /*new_bullet.transform.position = shot_loc.transform.position;
        new_bullet.transform.forward = shot_loc.transform.forward;*/
        new_bullet.transform.Rotate(new Vector3(Random.Range(-current_inaccuracy*.5f, current_inaccuracy*.5f), Random.Range(-current_inaccuracy*.5f, current_inaccuracy*.5f)));

        bullet_script new_bullet_script = new_bullet.GetComponent<bullet_script>();
        new_bullet_script.trail_size = bullet_size;
        new_bullet_script.damage = damage;
        new_bullet_script.pen = pen;
        new_bullet_script.shooter = viewid;
        new_bullet_script.isFake = false;
        if(!PhotonNetwork.IsConnected) new_bullet_script.tank_shooter = GetComponentInParent<tank_stats>().gameObject;
        
        if(!bot) new_bullet.GetComponent<bullet_script>().play_hitsound = true;
        if(crosshair)crosshair.bloom();//purely aesthetic
        current_recoil += recoil_amt;
    }

    public void cool_down(){
        cooled_down = true;
    }
    public void check_release_trigger(){
        if(!Input.GetKey(KeyCode.Mouse0)) released_trigger = true;
    }

    public void zoominout()
    {
        if(bot)return;

        if(Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.Mouse1)){
            if(guncam.fieldOfView==ogfov){
                if(zoom==0)zoom = 4;
                guncam.fieldOfView = ogfov / zoom;
                scope_sens = 1/zoom;
                scope_vignette.SetActive(true);
            }else {
                guncam.fieldOfView = ogfov;
                scope_sens = 1;
                scope_vignette.SetActive(false);
            }
        }

        //if scoped and scrolling the mouse then zoom in/out even more
        if(Input.mouseScrollDelta.y!=0 && guncam.fieldOfView!=ogfov){
            guncam.fieldOfView -= Input.mouseScrollDelta.y * guncam.fieldOfView;
            if(guncam.fieldOfView > 60) guncam.fieldOfView += Input.mouseScrollDelta.y* guncam.fieldOfView;
        }
        
    }
    public void unscope()
    {
        if(bot)return;

        guncam.fieldOfView = ogfov;
        scope_sens = 1;
        scope_vignette.SetActive(false);
    }










    public void aim()
    {

        //transform.rotation = Quaternion.Euler(-camupdown-current_recoil, camangle, 0);
        lookat_mouse();
        if(bot)transform.position = shot_loc.transform.position;
        transform.LookAt(AIM_AT);
        player_aim_inputs();
        nonlocal_cam_aim_setDesiredAim();

        if(current_recoil>0){
            current_recoil -= current_recoil * 0.99f * Time.deltaTime;
            current_recoil -= 5 * Time.deltaTime;
        } else {current_recoil = 0;}


        if(local_cam_aim){
            transform.localRotation = Quaternion.Euler(-updown - current_recoil, angleInDegrees, 0);
        }else{
            transform.localRotation = Quaternion.Euler(updown + current_recoil, angleInDegrees, 0);
        }
        check_right_or_left();



        float old_horitonzal_rot; float old_vertical_rot;

        if(azimuth_and_elevation_same_obj)
        {
            old_horitonzal_rot = obj_vertical.transform.localEulerAngles.y; old_vertical_rot = obj_vertical.transform.localEulerAngles.x;

            obj_vertical.transform.rotation = Quaternion.RotateTowards(obj_vertical.transform.rotation, transform.rotation, vertical_traverse * Time.deltaTime);
            Vector3 vertrot = obj_vertical.transform.localEulerAngles;
            vertrot.x = Mathf.Clamp(180 - Mathf.Abs(vertrot.x-180), -vertical_bounds, vertical_bounds) * -Mathf.Sign(vertrot.x - 180);
            vertrot.z = 0;
            vertrot.y = (Mathf.Clamp(Mathf.Abs(vertrot.y-180)-180, -side_bounds, side_bounds) * -Mathf.Sign(180-vertrot.y) + 360) % 360; //Rotating rightwards is 0-180 degrees, Rotating leftwards is 360-0 degrees. So "reset" the observed angle to be 0 +/- 180 depending on right or left. Then, once clamped according to sideways bounds, convert back to normal euler angles.
            obj_vertical.transform.localEulerAngles = vertrot;

            if(Mathf.Abs(old_vertical_rot - obj_vertical.transform.localEulerAngles.x) > 0.05f||
            Mathf.Abs(old_horitonzal_rot - obj_vertical.transform.localEulerAngles.y) > 0.05f){
                create_spread();
            }
        }
        else
        {
            old_vertical_rot = obj_vertical.transform.localEulerAngles.x; old_horitonzal_rot = obj_horizontal.transform.localEulerAngles.y;

            obj_vertical.transform.rotation = Quaternion.RotateTowards(obj_vertical.transform.rotation, transform.rotation, vertical_traverse * Time.deltaTime);
            Vector3 vertrot = obj_vertical.transform.localEulerAngles;
            vertrot.y = 0; vertrot.z = 0;
            vertrot.x = Mathf.Clamp(180 - Mathf.Abs(vertrot.x-180), -vertical_bounds, vertical_bounds) * -Mathf.Sign(vertrot.x - 180);
            obj_vertical.transform.localEulerAngles = vertrot;
            //if(!bot) print(vertrot.x);

            obj_horizontal.transform.rotation = Quaternion.RotateTowards(obj_horizontal.transform.rotation, transform.rotation, horizontal_traverse * Time.deltaTime);
            Vector3 horrot = obj_horizontal.transform.localEulerAngles;
            horrot.x = 0; horrot.z = 0;
            horrot.y = (Mathf.Clamp(Mathf.Abs(horrot.y-180)-180, -side_bounds, side_bounds) * -Mathf.Sign(180-horrot.y) + 360) % 360;
            obj_horizontal.transform.localEulerAngles = horrot;


            if(Mathf.Abs(old_vertical_rot - obj_vertical.transform.localEulerAngles.x) > 0.05f||
            Mathf.Abs(old_horitonzal_rot - obj_horizontal.transform.localEulerAngles.y) > 0.05f){
                create_spread();
            }
        }


        

        
        if(local_cam_aim) 
        {
            transform.localRotation = Quaternion.Euler(-updown - current_recoil, angleInDegrees, 0);
        } else
        {
            transform.rotation = Quaternion.Euler(-camupdown - current_recoil, camangle, 0);
        }


        if(bot)return;

        if(sight_loc)transform.position = sight_loc.transform.position;

        if(using_ogpos) transform.localPosition = og_pos;
        if(third_person_view && guncam.fieldOfView == ogfov)
        {
            if(cam_distance ==0)cam_distance = 7;//default cam distance
            if(cam_height==0) cam_height = 1;//default cam height

            transform.position += transform.up * cam_height;

            if(ignore_cam_raycast){
                transform.position -= transform.forward * cam_distance;  
            }else{
                RaycastHit hit;
                bool didHit = Physics.Raycast(transform.position, -transform.forward, out hit, cam_distance);
                if(didHit){
                    transform.position = hit.point;
                    transform.position += transform.forward*0.1f;
                }else{
                    transform.position -= transform.forward * cam_distance;  
                }
            }
        }
    }


    //matches from to be on the same "quadrant" as to. For example if to = 720 then from will go from 0 to 720.
    public float plusminus360to(float from, float to){
        if(Mathf.Abs(from-to) <= 360) 
        {
            return from;
        }
        else if(from - to >= 360)
        {
            return plusminus360to(from - 360, to);
        } else 
        {
            return plusminus360to(from + 360, to);
        }
    }
    public void lookat_mouse(){
        if(bot)return;

        transform.rotation = Quaternion.Euler(-camupdown-current_recoil, camangle, 0);
        AIM_AT = transform.position + transform.forward;
        RaycastHit ray;
        bool hit = Physics.Raycast(transform.position, Camera.main.transform.forward, out ray, 1000);

        //jump to the sight position and aim towards the raycast hit (where the player is actually looking at)
        if(hit) 
        {
            transform.position = shot_loc.transform.position;
            //transform.LookAt(ray.point);
            AIM_AT = ray.point;
        }
    }

    public void player_aim_inputs(){
        if(bot)return;

        float side_input = Input.GetAxis("Mouse X") * scope_sens * AAA.mouse_sens;
        float vertical_input = Input.GetAxis("Mouse Y") * scope_sens * AAA.mouse_sens;
        if (settings_script.settings_active)
        {
            side_input = 0;
            vertical_input = 0;
        }

        if (local_cam_aim)
        {
            angleInDegrees += side_input;
            updown += vertical_input;
            angleInDegrees = plusminus360to(angleInDegrees, 0);
            updown = plusminus360to(updown, 0);
        }
        else
        {
            camangle += side_input;
            camupdown += vertical_input; if (Mathf.Abs(camupdown) > 90) camupdown = Mathf.Sign(camupdown) * 90;
        }

        if(side_bounds!=360 && Mathf.Abs(angleInDegrees) > side_bounds)  angleInDegrees = Mathf.Sign(angleInDegrees) * side_bounds;
        if(Mathf.Abs(updown) > vertical_bounds)  updown = Mathf.Sign(updown) * vertical_bounds;



    }
    public void nonlocal_cam_aim_setDesiredAim(){
        if(local_cam_aim)return;

        if(transform.localEulerAngles.y >180){
            angleInDegrees = Mathf.MoveTowardsAngle(angleInDegrees, transform.localEulerAngles.y-360, 1);
        } else{
            angleInDegrees = Mathf.MoveTowardsAngle(angleInDegrees, transform.localEulerAngles.y, 1);
        }
        if(transform.localEulerAngles.x >180){
            updown = Mathf.MoveTowards(updown, transform.localEulerAngles.x-360, 1);//when aiming above the horizon (rotation x is 359 or something)
        } else{
            updown = Mathf.MoveTowards(updown, transform.localEulerAngles.x, 1);
        }
    }

    //when local_cam_aim is off (gunner aims independent of driver and is not affected by tank rotation),  the gunner aim jitters a lot when the driver is turning. So don't do that, basically.
    public void unjitter_cam(){
        if(bot)return;

        if(local_cam_aim) 
        {
            transform.localRotation = Quaternion.Euler(-updown - current_recoil, angleInDegrees, 0);
        } else
        {
            transform.rotation = Quaternion.Euler(-camupdown - current_recoil, camangle, 0);
        }
        transform.position = sight_loc.transform.position;

        if(third_person_view && guncam.fieldOfView == ogfov){transform.position -= transform.forward * cam_distance;  transform.position += transform.up * cam_height;}
    }



    public void create_spread(){
        float accurize_rate = (max_inaccuracy - inaccuracy) / 1;
        current_inaccuracy += accurize_rate * 2 * Time.deltaTime;
    }
    public void dispersion()
    {
        float accurize_rate = (max_inaccuracy - inaccuracy) / aim_time; 
        current_inaccuracy -= accurize_rate * Time.deltaTime;

        if(current_inaccuracy < inaccuracy) current_inaccuracy = inaccuracy;
        if(current_inaccuracy > max_inaccuracy) current_inaccuracy = max_inaccuracy;
    }
    public void check_right_or_left(){
        /*float angleToLeft = 0;
        float angleToRight = 0;
        //check to the left
        if(local_cam_aim){
            transform.localRotation = Quaternion.Euler(-updown - current_recoil, angleInDegrees-1, 0);
        }else{
            transform.localRotation = Quaternion.Euler(updown + current_recoil, angleInDegrees-1, 0);
        }
        angleToLeft = Vector3.Angle(transform.forward, AIM_AT-transform.position);

        //check to the right
        if(local_cam_aim){
            transform.localRotation = Quaternion.Euler(-updown - current_recoil, angleInDegrees+1, 0);
        }else{
            transform.localRotation = Quaternion.Euler(updown + current_recoil, angleInDegrees+1, 0);
        }
        angleToRight= Vector3.Angle(transform.forward, AIM_AT-transform.position);


        if(angleToRight<=angleToLeft){
            to_right = true;
        }else{
            to_right = false;
        }*/
        to_right = Vector3.Dot(AIM_AT - transform.position, transform.right) > 0;



        if (local_cam_aim)
        {
            transform.localRotation = Quaternion.Euler(-updown - current_recoil, angleInDegrees, 0);
        }
        else
        {
            transform.localRotation = Quaternion.Euler(updown + current_recoil, angleInDegrees, 0);
        }
    }


    public void aim2(){
        player_aim_inputs();
        lookat_mouse();
    }
}
