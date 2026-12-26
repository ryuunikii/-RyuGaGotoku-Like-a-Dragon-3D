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
        
    }

    public Vector3 GetOrbitingInput(){
        Vector3 velocity = new Vector3(); 
        return velocity;
    }
}