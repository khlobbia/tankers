using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon.StructWrapping;
using Photon.Pun;
using UnityEngine;

public class bot_driver : MonoBehaviour
{
    [HideInInspector]public tank_driving_script driving;
    [HideInInspector]public PhotonView view;
    [HideInInspector]public bot_gunner gunner;
    public bool enemy;
    public int type=0;//0 for light tank, 1 for medium
    public bool TD; //the tank will turn to face the target (when idle) more accurately
    public bool isDriving;
    [HideInInspector] public Vector3 destination;
    private int angleamt; //when angling the front of the tank towards the tank (when not driving around), each bot tank will slightly angle the tank a specific amount of degrees. This amount is randomly chosen for each tank when it's created.

    public GameObject testank;
    private bool checking_reorient;

    public waypoint_contact waypoint;
    private tank_stats target;
    private float dist_waypoint;
    private int flank_angle;//when bots drive, their waypoint is directed towards the closest enemy, except slightly angled by a random amount. Light tanks can angle +-90 degrees away from the enemy, medium tanks +-45, heavy tanks +-30.

    private float dist_mult;//when finding a new waypoint and for example if the place is really tight and not very spacious (lots of buildings in the way), and the bot cannot find a clear location to move to, keep on decreasing the max distance of the waypoint so that it can more quickly find a closer, unbostructed waypoint

    void Start()
    {
        driving = GetComponentInParent<tank_driving_script>();
        view = GetComponentInParent<tank_stats>().GetComponent<PhotonView>();
        gunner = GetComponent<bot_gunner>();
        isDriving = false;
        angleamt = Random.Range(0, 30);
        if(TD)angleamt = 3;
        checking_reorient = false;
        if(type==0){flank_angle=90;}else if(type==1){flank_angle = 60;}else if(type==2){flank_angle=30;}

        //if(view.IsMine)start_drive_to(new Vector3(20, 0, 55));
        //InvokeRepeating("drivetoplayer", 1, 1);
        new_waypoint();
        occasional_stop();
    }
    public void drivetoplayer(){
        start_drive_to(testank);
    }
    public void occasional_stop(){
        if(view.IsMine){
            stop_driving();
        }

        if(type==0){
            Invoke("occasional_stop", Random.Range(20, 40));
        } 
        else if(type==0){
            Invoke("occasional_stop", Random.Range(5, 15));
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        destination.y = view.transform.position.y;

        if(view.IsMine || !PhotonNetwork.IsConnected)
        {
            drive();
            turn_towards_target();
            reorient();
            if(Vector3.SqrMagnitude(transform.position - waypoint.waypoint_pos)<16 && type==0) new_waypoint();//light tanks keep on refreshing waypoints; they keep driving further when reaching a new waypoint
        }
        //waypoint.transform.position = waypoint.waypoint_pos;
        waypoint.transform.position = destination;
    }


    public void start_drive_to(GameObject to_gameobject){start_drive_to(to_gameobject.transform.position);}
    public void start_drive_to(Vector3 new_destination){
        isDriving = true;
        destination = new_destination;

    }
    public void stop_driving(){
        isDriving = false;
        set_inputs(0, 0);
    }

    public void drive(){
        if(!isDriving)return;

        float dest_dist = Vector3.SqrMagnitude(destination- view.transform.position);
        if(gunner.targeting&& (type==1 || type==2) && Vector3.SqrMagnitude(view.transform.position- gunner.targeting.transform.position)<100){
            stop_driving();
            turn_towards_target();
            return;
        }
        if(dest_dist < 4 && driving.vel.magnitude/driving.max_speed < 0.1)//once reached destination and pretty much stopped then complete the drive 
        {
            stop_driving();
            return;
        }

        float angle_to_destination = Vector3.Angle(view.transform.forward, destination - view.transform.position);
        float side_dot = Vector3.Dot(destination-view.transform.position, view.transform.right);//if positive, destination is rightwards. if negative, destination is leftwards.
        //print("angle: "+angle_to_destination);

        if(angle_to_destination < 5)
        {
            set_inputs(1, 0);
            if(dest_dist < 36 && driving.vel.magnitude/driving.max_speed > 0.5) set_inputs(-1, 0);//braking if approaching destination fast
            if(dest_dist < 16 && driving.vel.magnitude/driving.max_speed > 0.1) set_inputs(0, 0);//coasting if very close to destination
        }
        else if(angle_to_destination < 30)
        {
            if(side_dot>0) set_inputs(1, 1);
            if(side_dot<0) set_inputs(1, -1);
        }else
        {
            if(side_dot>0)set_inputs(0, 1);
            if(side_dot<0)set_inputs(0, -1);    
        }
    }
    public void set_inputs(int forward, int sideways){ driving.forward_input = forward; driving.side_input = sideways;}

    public void turn_towards_target(){
        //when idle (not driving to a destination), turn the front of the tank towards the target 
        if(isDriving)return;
        if(!gunner || !gunner.targeting){set_inputs(0, 0); return;}

        float side_dot = Vector3.Dot(destination-view.transform.position, view.transform.right);//see more aobut this in drive()
        float angle_to_target = Vector3.Angle(view.transform.forward, gunner.targeting.transform.position - view.transform.position);

        if(angle_to_target > angleamt){
            if(side_dot > 0) set_inputs(0, 1);
            if(side_dot< 0) set_inputs(0, -1);
        }
    }   

    public void reorient(){
        if(driving.flipped_over){
            if(!checking_reorient){
                checking_reorient = true;
                Invoke("really_reorient", 5);//make sure the tank isn't just rolling, make sure it's actually upside down and stuck before reorienting
            }
        }
    }
    public void really_reorient(){
        if(driving.flipped_over) driving.start_reorienting();
        checking_reorient = false;
    }









    public void new_waypoint(){
        if(view.IsMine||!PhotonNetwork.IsConnected){
            //choose a random tank of the opposing team to target
            target = null;
            List<tank_stats> lookinglsit = enable_controls.FRIENDLY_TANKS;
            if(enemy){
                if(enable_controls.FRIENDLY_TANKS.Count<=0)return;
                target = enable_controls.FRIENDLY_TANKS[Random.Range(0, enable_controls.FRIENDLY_TANKS.Count)];
                lookinglsit = enable_controls.FRIENDLY_TANKS;
            }else{
                if(enable_controls.RED_TANKS.Count<=0)return;
                target = enable_controls.RED_TANKS[Random.Range(0, enable_controls.RED_TANKS.Count)];
                lookinglsit = enable_controls.RED_TANKS;
            }
            //target closest oponenet
            for(int i = 0; i < lookinglsit.Count; i++){
                float tempdist = Vector3.SqrMagnitude(driving.stats.transform.position - lookinglsit[i].transform.position);
                float disttarget = Vector3.SqrMagnitude(driving.stats.transform.position - target.transform.position);
                if(tempdist < disttarget) target = lookinglsit[i];
            }

            choose_waypoint_pos();
        }
        waypoint.enabled = false;
        //Invoke("new_waypoint", Random.Range(5, 10));
        if(type==0){
            Invoke("new_waypoint", Random.Range(20, 90));
        } 
        else if(type==1){
            Invoke("new_waypoint", Random.Range(10, 20));
        }
        
    }
    public void choose_waypoint_pos()
    {
        //read explanation in variable declaration for dist_mult. TLDR: decreasing waypoint distance after each unsuccessful search in order to find an unbostructed waypoint more quickly
        dist_mult -= 0.1f;
        if(dist_mult<=0.1f) dist_mult = 1;
        //choose a random position that's a bit far towards the direction of the target
        //moves in random direction toward target in a 180 degree arc (90 degrees to either way)
        Vector3 dir_to_target = target.transform.position - driving.stats.transform.position;
        Vector3 dir_of_waypoint = Quaternion.AngleAxis(Random.Range(-flank_angle, flank_angle), Vector3.up) * dir_to_target;
        dist_waypoint = Random.Range(10, 100) * dist_mult;
        Vector3 pos_of_waypoint = dir_of_waypoint.normalized * dist_waypoint + driving.stats.transform.position;
        waypoint.transform.position = pos_of_waypoint - Vector3.up*100;//getting waypoint out of the way so the downwards raycast doesnt hit the waypoint itself then offset the waypoint upwards

        //use a raycast from high above to make sure to get the position exactly on the ground
        RaycastHit hit;
        bool didHit = Physics.Raycast(pos_of_waypoint + Vector3.up * 100, Vector3.down, out hit, 200);
        if(didHit) pos_of_waypoint = hit.point;

        //activate the waypoint detector at the location
        waypoint.waypoint_pos = pos_of_waypoint;
        waypoint.enabled = true;

        //after 0.1 secs or so, check to see if touching environment buildings. If so, relocate and try again
        Invoke("check_waypoint_pos", 0.1f);
    }
    public void check_waypoint_pos(){
        //after 0.1 secs or so, check to see if touching environment buildings. If so, relocate and try again
        if(waypoint.colliding)
        {
            choose_waypoint_pos();
        } 
        else
        {
            //raycast from the bot tank to make sure it's line of sight. If not, relocate and try again
            RaycastHit hit;
            //bool didHit = Physics.Raycast(driving.stats.transform.position + (waypoint.waypoint_pos - driving.stats.transform.position)*5, waypoint.waypoint_pos - driving.stats.transform.position, out hit, dist_waypoint);
            bool didHit = Physics.Raycast(driving.stats.transform.position, waypoint.waypoint_pos - driving.stats.transform.position, out hit, dist_waypoint, ~LayerMask.GetMask("ARMOR", "Ignore Raycast"));
            if(didHit && !hit.collider.GetComponent<Terrain>() && !hit.collider.GetComponent<waypoint_contact>()){
                choose_waypoint_pos();
            } else{
                //if all good, start drive to waypoint.
                confirm_waypoint_pos();
            }
        }
    }
    public void confirm_waypoint_pos(){
        //if all good, start drive to waypoint.
        start_drive_to(waypoint.waypoint_pos);

        dist_mult = 0;
    }
}
