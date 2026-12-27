using System;
using Polyphase;


public class Quickstep : PlayerState{

    public float duration = 0.2f; 
    public float distance = 8;
    Vector3 direction;
    float init_speed;
    public override void EnterState()
    {   
        //animation params
        anim_name = "Running";
        loop_animation = false;

        base.EnterState();
       
        //Get the quickstep direction: if no direction is available from input default to backwards relative to the player mesh.
       if(Math.Sqrt(player.input_direction.Length2()) > 0.15){
            direction = player.GetOrbitingInput(player.input_direction);
        }
        else{
            direction = player.mesh.GetForwardVector();
        }

        direction.Y = 0; //no vertical movement

        init_speed = 90;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        float progress = GetCurrentStateTime() / duration; //how far along we are on the quickstep.

        float speed = init_speed * (1-progress) * (1-progress); //lowers the speed smoothly as the state progresses. 

        player.velocity_component.velocity = new Vector3(direction.X * speed, 0, direction.Z * speed); //move the player.

        //state transitions
        if(WorksLongerThan(duration)){
            state_machine.ChangeState("Idle");
        }
    
    }
    
}