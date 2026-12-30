using System;
using System.Security.Cryptography.X509Certificates;
using Polyphase;

//the player class
public class Player : Script3D{
    public static Player Instance;
    
    //inspector values
    [Property] float max_speed = 0;
    [Property] float acceleration = 0;
    [Property] float decceleration = 0;
    
    Camera3D camera;
    public float camera_zoom = 1;
    public Vector3 input_direction  = new Vector3(); //input direction given from the input component.
    public bool locked_on = false;
    public float heavy_charge_amount = 0;
    
    //Components
    public InputHandler input_handler;
    StateMachine state_machine;
    Box3D collider;
    public Node3D camera_focus;
    public VelocityComponent velocity_component;
    public AnimationController animation_controller;
    public Targetable target; //The targetable component of the closest enemy.
    public SkeletalMesh3D mesh;

    public string style = "Classic"; //for style switching
    public float reverse_threshold = -0.5f; //for reverse attacks (in reborn style)
    public bool is_reverse = false;
    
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
        camera = (Camera3D)FindChild("Camera", true);
        mesh = (SkeletalMesh3D)FindChild("Skeletal Mesh", true);

        //create components
        velocity_component = new VelocityComponent(this, collider);
        input_handler = new InputHandler();
        state_machine = new StateMachine();
        animation_controller = new AnimationController();

        
        //set component parameters
        velocity_component.max_speed = max_speed;
        velocity_component.acceleration = acceleration;
        velocity_component.decceleration = decceleration;
        
        animation_controller.mesh = mesh;

        //initialize state machine with all it's states
        AddState("Idle", new Idle());
        AddState("Moving", new Moving());
        AddState("Quickstep", new Quickstep());
        AddState("Guarding", new Guarding());
        AddState("StyleSwitch", new StyleSwitch());
        AddState("CLightAttack1", new CLightAttack1());
        AddState("CHeavyAttack2Charge", new CHeavyAttack2Charge());
        AddState("CHeavyAttack2", new CHeavyAttack2());
        AddState("CDoubleHeavyAttack1Charge", new CDoubleHeavyAttack1Charge());
        AddState("CDoubleHeavyAttack1", new CDoubleHeavyAttack1());
        AddState("RLightAttack1", new RLightAttack1());
        AddState("RHeavyAttack2Charge", new RHeavyAttack2Charge());
        AddState("RHeavyAttack2", new RHeavyAttack2());
        AddState("RDoubleHeavyAttack1Charge", new RDoubleHeavyAttack1Charge());
        AddState("RDoubleHeavyAttack1", new RDoubleHeavyAttack1());
        AddState("RTrippleHeavyAttack1Charge", new RTrippleHeavyAttack1Charge());
        AddState("RTrippleHeavyAttack1", new RTrippleHeavyAttack1());
        AddState("RReverseHeavyAttack2Charge", new RReverseHeavyAttack2Charge());
        AddState("RReverseHeavyAttack2", new RReverseHeavyAttack2());
        AddState("RDoubleReverseHeavyAttack1Charge", new RDoubleReverseHeavyAttack1Charge());
        AddState("RDoubleReverseHeavyAttack1", new RDoubleReverseHeavyAttack1());



        style = "Classic";

        state_machine.ChangeState("Idle"); //start off in the idle state
        
    }
    
    public override void Tick(float deltaTime)
    {   
        //locking on and getting closest target
        locked_on = input_handler.IsLockedOn();

        if (locked_on && GetClosestTarget(GetWorldPosition()) != null){
            target = GetClosestTarget(GetWorldPosition());
        } 

        //get input
        input_direction = input_handler.GetInputVector();
        
        velocity_component.Move(deltaTime);
        
        state_machine.Update(deltaTime);
    }

    public Vector3 GetOrbitingInput(Vector3 direction){ //returns an input direction relative to a target for the player to orbit around.
        Vector3 result = new Vector3(); 

        //the raw input direction
        float x_speed = direction.X; 
        float z_speed = direction.Z;

        Vector3 orbit_target = new Vector3();

        if (locked_on){ //if the player is locked on the orbiting target is the closest enemy, if not it's the camera.
            //flip the input direction if the player is locked on (since the enemy is in front of the player and the camera is always behind)
            x_speed = x_speed * -0.75f;
            z_speed = z_speed * -0.75f;

            orbit_target = target.GetPosition();
        }
        else{
           orbit_target = camera.GetWorldPosition();
        }

        orbit_target.Y = 0;

        Vector3 player_position = GetWorldPosition(); //the player's current position
        player_position.Y = 0;

        if(z_speed != 0){ // forward/back movement: move towards or away from the target. 
            Vector3 dif = orbit_target - player_position;
            float dif_len = (float)Math.Sqrt(dif.Length2());

            Vector3 dir = dif * (1/dif_len);

            result = result - dir * z_speed;
        }


        if(x_speed != 0){ // left/right movement: move in a circle around the target. 
            float d = x_speed * max_speed / 30; //how far we want to travel along the circle in 1 step.
            
             //direction and distance to target
            Vector3 target_direction = orbit_target - player_position;
            float distance_to_target = (float)Math.Sqrt(target_direction.Length2());

            if(distance_to_target > 0.001){
                //getting the angle for the circle to rotate the direction
                float alpha = 2 * (float)Math.Asin(d/(2 * distance_to_target));

                //rotate the line between the player and target by the above angle so we can move along it. 
                Vector3 rotated_direction = Vector3.Rotate(target_direction, -alpha, new Vector3(0, 1, 0));
                Vector3 d_vector = orbit_target - rotated_direction - player_position;

                //keep only the direction and not the length
                float step_len = (float)Math.Sqrt(d_vector.Length2());
                if(step_len > 0.001){
                    result = result + d_vector * (Math.Abs(x_speed) / step_len);              
                }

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

    public void FaceTarget(float delta_time){ //makes the mesh face the targeted enemy.
        if(!locked_on || target == null || is_reverse){ //safeguard
            return;    
        }
        
        Vector3 direction = target.GetPosition() - GetWorldPosition(); //Horizontal direction from player to target
        direction.Y = 0;

        float target_yaw = (float)Math.Atan2(direction.X, direction.Z) * 57.29579f; //get the yaw and convert into degrees

        float current_yaw = mesh.GetRotation().Y;

        //always get the shortest distance so the player doesn't end up rotating the long way around
        float difference = target_yaw - current_yaw;
        while(difference > 180){
            difference -= 360;
        }
        while(difference < -180){
            difference += 360;
        }

        //rotate the mesh. Framerate independent.
        float t = 1f - (float)Math.Exp(-15 * delta_time);
        mesh.SetRotation(new Vector3(0, current_yaw + difference * t, 0));
    }

    public void RotateMesh(){//rotates the mesh in the direction of the velocity.
        float angle_rad = (float)Math.Atan2(velocity_component.velocity.X, velocity_component.velocity.Z); //angle of the velocity
        float angle_deg = Mathf.Deg(angle_rad); //convert into degrees

        mesh.SetRotation(new Vector3(0, angle_deg, 0)); //rotate the mesh
        
    }

    public void AddState(String name, PlayerState state){ //Initializes states and sets the player field to itself
        state.player = this;
        state_machine.Initialize(name, state);
    }

    public Node3D GetCameraFocus(){
        return camera_focus;
    }

    public float GetCameraZoom(){
        return camera_zoom;
    }
    
    public void FaceDirection(Vector3 direction){//make the player face the given direction
        if(direction.X * direction.X + direction.Z * direction.Z < 0.0001f){
            return;
        }

        //rotate the mesh
        float yaw = (float)Math.Atan2(direction.X, direction.Z) * 57.29578f; 
        mesh.SetRotation(new Vector3(0, yaw, 0));
    }

    public void FaceAttackDirection(){
        if(locked_on && target != null && !is_reverse){
           FaceDirection(target.GetPosition() - GetWorldPosition());
           return;
        }

        if(input_direction.Length2() > 0.0001f){
            FaceDirection(GetOrbitingInput(input_direction.Normalize()));
        }
    }

    public bool IsInputBackwards(){ //checks if the input is backwards (for reverse finishers)
        if(Math.Sqrt(GetOrbitingInput(input_direction.Normalize()).Length2())  < 0.0001f){
            return false;
        }

        //get the input_direction
        Vector3 direction = GetOrbitingInput(input_direction.Normalize());
        direction.Y = 0;

        float dir_len = (float)Math.Sqrt(direction.Length2());
        if(dir_len  < 0.001f){
            return false;
        }
        direction = direction * (1/dir_len);

        //Get where the model is currently facing
        Vector3 facing = -mesh.GetForwardVector();
        facing.Y = 0;
        
        float facing_len = (float)Math.Sqrt(facing.Length2());
        if(facing_len  < 0.001){
            return false;
        }
        
        facing = facing * (1/facing_len);

        return Vector3.Dot(direction, facing) < reverse_threshold;
    }
    
}