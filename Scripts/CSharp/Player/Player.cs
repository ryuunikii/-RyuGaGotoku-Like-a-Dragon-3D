using System;
using Polyphase;

//the player class
public class Player : Script3D{
    public static Player Instance;
    
    //inspector values
    [Property] float max_speed = 0;
    [Property] float acceleration = 0;
    [Property] float decceleration = 0;

    Vector3 input_direction  = new Vector3(); //input direction given from the input component.
    bool locked_on = false;

    //Components
    InputHandler input_handler;
    StateMachine state_machine;
    Box3D collider;
    public Node3D camera_focus;
    VelocityComponent velocity_component;
    CameraController camera;
    Targetable target; //The targetable component of the closest enemy.

    public override void Create()
    {
        base.Create();
        Instance = this;
    }
    public override void Start(){
        base.Start();
        
        //get child nodes
        collider = (Box3D)FindChild("Collider", true);
        camera_focus = (Node3D)FindChild("Camera Focus", true);
        camera = CameraController.Instance;

        //create components
        velocity_component = new VelocityComponent(this, collider);
        input_handler = new InputHandler();
        state_machine = new StateMachine();

        velocity_component.max_speed = max_speed;
        velocity_component.acceleration = acceleration;
        velocity_component.decceleration = decceleration;

        
    }
    
    public override void Tick(float deltaTime)
    {   
        locked_on = input_handler.IsLockedOn();

        if (locked_on){
            target = GetClosestTarget(GetWorldPosition());
        } 

        GetOrbitingInput(input_handler.GetInputVector());
    }

    public Vector3 GetOrbitingInput(Vector3 direction){ //returns an input direction relative to a target for the player to orbit around.
        Vector3 result = new Vector3(); 

        //the raw input direction
        float x_speed = direction.X; 
        float z_speed = direction.Z;

        Vector3 t = new Vector3();

        if (locked_on){ //if the player is locked on the orbiting target is the closest enemy, if not it's the camera.
            //flip the input direction if the player is locked on (since the enemy is in front of the player and the camera is always behind)
            x_speed = x_speed * -1;
            z_speed = z_speed * -1;

            t = target.GetPosition();
        }
        else{
           t = camera.camera.GetWorldPosition();
        }

        Vector3 orbit_target = new Vector3(t.X, 0, t.Z); //the orbit target

        Vector3 p = GetWorldPosition();
        Vector3 player_position = new Vector3(p.X, 0, p.Z); //the player's current position

        //direction and distance to target
        Vector3 target_direction = orbit_target - player_position;
        float distance_to_target = (float)Math.Sqrt(target_direction.Length2());

        if(distance_to_target < 0.001){ //return if there's no direction to move in
            return result;    
        }

        if(z_speed != 0){ // forward/back movement: move towards or away from the target. 
            Vector3 dir = target_direction * (1/distance_to_target);

            result = result - dir * z_speed;
        }

        if(x_speed != 0){ // left/right movement: move in a circle around the target. 
            float d = x_speed * max_speed / 30; //how far we want to travel along the circle in 1 step.
            
            //getting the angle for the circle to rotate the direction
            float ratio =  Math.Clamp(d / (2 * distance_to_target), -1, 1); //safeguard
            float alpha = 2 * (float)Math.Asin(ratio) * 57.29578f;

            //rotate the line between the player and target by the above angle so we can move along it. 
            Vector3 rotated_direction = Vector3.Rotate(target_direction, alpha, new Vector3(0, 1, 0));
            Vector3 d_vector = orbit_target - rotated_direction - player_position;


            //keep only the direction and not the size of the step as that's the velocity component's job.
            float step_len = (float)Math.Sqrt(d_vector.Length2());
            if(step_len > 0.0001f){
                float s = Math.Abs(x_speed) / step_len;
                result = result + d_vector * s;
            }
        }

        result.Y = 0; // vertical input remains 0

        return result;
    }


    Targetable GetClosestTarget(Vector3 position){ //returns the targetable component of the enemy closest to the player.
        Targetable closest = null; //the closest enemy's targetable component.
        float distance_to_closest = float.MaxValue; //the distance to the closest enemy.

        //Checks every targetable in the scene to see which is closest to the player.
        foreach(Targetable t in Targetable.Targets){
            Vector3 pos = t.GetPosition(); //gets the enemy's position

            //Gets the difference between the enemy's position and the player's position.
            float dx = pos.X - position.X;
            float dz = pos.Z - position.Z;
            float difference = dx * dx + dz * dz;  

            if(difference < distance_to_closest){ //if the distance to the player is less than what it was for the last enemy, the current enemy is the closest.
                distance_to_closest = difference; 
                closest = t; 
            }    
        }

        return closest;    
    }
}