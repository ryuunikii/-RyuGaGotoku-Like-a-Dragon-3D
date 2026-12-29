using System;
using Polyphase;

//Third person camera controller made to follow the player smoothly. 
public class CameraController : Script{
    //inspector values
    [Property] public float sensitivity = 0.5f;
    [Property] public float min_limit = 0.5f;
    [Property] public float max_limit = 2.5f;
    [Property] public float focus_speed = 5f;
    [Property] public float zoom_in_speed = 1f;
    [Property] public float zoom_out_speed = 2f;
    
    float zoom = 1;

    Node3D player;
    public Camera3D camera; //the camera
    Node3D focus_point; //what the camera is looking at
    public Node3D nest; //smoothly follows player and camera hangs off of it
    Node3D mount; //where the camera wants to be

    Vector3 offset = new Vector3(0, 0, 0); //Vector from the mount to the camera. Rotating this lets the camera orbit.

    public override void Create(){
        base.Create();

    }

    public override void Start(){
        base.Start();
        
        //get all child nodes
        camera = (Camera3D)FindChild("Camera", true);
        focus_point = (Node3D)FindChild("Focus Point", true);
        nest = (Node3D)FindChild("Camera Nest", true);
        mount = (Node3D)FindChild("Camera Mount", true);
        player = (Node3D)GetParent();
        if (Math.Sqrt(offset.Length2()) == 0){ //set the offset to the distance between the camera and focus point.
            offset = (camera.GetWorldPosition() - focus_point.GetWorldPosition()) * 1.5f;
        }
    }

    public override void Tick(float deltaTime){
        MoveFocusPoint(deltaTime);
        MoveCameraMount(deltaTime);
        MoveCamera();
    }

    

    float FollowFactor(float deltaTime){ //Helper function to calculate the distance left to travel, gives the same feel no matter the framerate.
        return 1f - (float)Math.Exp(-focus_speed * deltaTime);
    }

    
    void MoveFocusPoint(float deltaTime){ //Smoothly moves the focus point towards the player.

        Node3D camera_focus = (Node3D)Lua.Call(player, "GetCameraFocus");

        Vector3 current_pos = focus_point.GetWorldPosition(); //where the focus point is now
        Vector3 target_pos = camera_focus.GetWorldPosition(); //target position of the focus point
       
        Vector3 new_focus = current_pos; //start at the current position.


        float distance = (float)Math.Sqrt((current_pos - target_pos).Length2()); //distance between where the focus point is now and it's target.
       
        if (distance > 0.01f){ //move the focus point only when we're farther than 0.01 units away.
            float t = FollowFactor(deltaTime);
            new_focus = new Vector3(
                current_pos.X + (target_pos.X - current_pos.X) * t,
                current_pos.Y + (target_pos.Y - current_pos.Y) * t,
                current_pos.Z + (target_pos.Z - current_pos.Z) * t);
        }

        focus_point.SetWorldPosition(new_focus); //actually move the focus point to the new position

        RotateOffset(current_pos, new_focus);
    }

    
    void MoveCameraMount(float deltaTime){ //moves the mount towards the player, then puts the nest at mount + offset.
        Node3D camera_focus = (Node3D)Lua.Call(player, "GetCameraFocus");

        Vector3 current_pos = mount.GetWorldPosition(); //where the mount is now
        Vector3 target_pos = camera_focus.GetWorldPosition(); //the player's position

        //smoothly move the mount to the player
        float t = FollowFactor(deltaTime);
        Vector3 new_pos = new Vector3(
            current_pos.X + (target_pos.X - current_pos.X) * t,
            current_pos.Y + (target_pos.Y - current_pos.Y) * t,
            current_pos.Z + (target_pos.Z - current_pos.Z) * t);

        mount.SetWorldPosition(new_pos); //actually move the mount to the new position;
        
        float target_zoom = (float)Lua.Call(player, "GetCameraZoom");
        float zoom_speed = target_zoom < zoom ? zoom_in_speed : zoom_out_speed;
        zoom += (target_zoom - zoom) * (1f -(float)Math.Exp(-zoom_speed * deltaTime));

        nest.SetWorldPosition(mount.GetWorldPosition() + offset * zoom); //move the next to the mount's position + the offset vector
    }

    void MoveCamera(){ //moves the actual camera itself
        camera.SetWorldPosition(nest.GetWorldPosition()); //set the camera's position to the nest's position

        Vector3 camera_position = camera.GetWorldPosition(); //the camera's position
        Vector3 focus_position = focus_point.GetWorldPosition(); //what the camera should be looking at

        //look at the focus point only when it's more than 0.01 units away to avoid jitter.
        if (Math.Sqrt((camera_position - focus_position).Length2()) > 0.01f){
            camera.LookAt(focus_position);
        }
    }

    void RotateOffset(Vector3 old_focus, Vector3 new_focus){ //rotate the offset around the y axis so that the camera orbits instead of moving straight.
        //We don't care about the y axis of our positions.
        Vector3 new_focus_projected = new Vector3(new_focus.X, 0, new_focus.Z); 
        Vector3 old_offset_projected = new Vector3(-offset.X, 0, -offset.Z);
    
        Vector3 center = old_focus + offset; //where the camera is
        Vector3 center_projected = new Vector3(center.X, 0, center.Z);

        Vector3 new_direction = new_focus_projected - center_projected; //distance between the camera and the focus point.

        float dot = Vector3.Dot(new_direction, old_offset_projected); 

        float length = (float)Math.Sqrt(new_direction.Length2() * old_offset_projected.Length2());

        if (length == 0){
            return;
        }

        float cos_angle = Math.Clamp(dot / length, -1f, 1f); 

        float alpha = (float)Math.Acos(cos_angle); //angle to rotate around.

        Vector3 decider = Vector3.Cross(new_direction, old_offset_projected); //Decides whether to go clockwise or counter clockwise.

        if (decider.Y < 0){
            offset = Vector3.Rotate(offset, alpha, new Vector3(0, 1, 0));
        }
        else{
            offset = Vector3.Rotate(offset, -alpha, new Vector3(0, 1, 0));
        }
    }
}