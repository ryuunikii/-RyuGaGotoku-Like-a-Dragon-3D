using System;
using Polyphase;


public class Quickstep : PlayerState{

    public float duration = 0.4f; 
    public float distance = 30;
    Vector3 direction;
    float init_speed;
    float delay = 0.05f;
    public override void EnterState()
    {   
        //animation params & quickstep direction
        //Get the quickstep direction: if no direction is available from input default to backwards relative to the player mesh.
       if(Math.Sqrt(player.input_direction.Length2()) > 0.15){
            anim_name = "Running";
            loop_animation = false;
            direction = player.GetOrbitingInput(player.input_direction);
        }
        else{
            anim_name = "Quickstep";
            loop_animation = false;
            direction = player.mesh.GetForwardVector();
        }
        

        base.EnterState();
       
      
        direction.Y = 0; //no vertical movement

        init_speed = 90;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        if (WorksLongerThan(delay)){
            float progress = GetCurrentStateTime() / duration; //how far along we are on the quickstep.

            float speed = init_speed * (1-progress) * (1-progress); //lowers the speed smoothly as the state progresses. 

            player.velocity_component.velocity = new Vector3(direction.X * speed, 0, direction.Z * speed); //move the player.
        }

        //state transitions
        if(WorksLongerThan(duration)){
            if(Math.Sqrt(player.input_direction.Length2()) <= 0.15){
                state_machine.ChangeState("Idle");        
            }
            else{
                state_machine.ChangeState("Moving");     
            }
            
        }
    
    }
    
}