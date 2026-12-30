using System;
using Polyphase;

public class PlayerAttackState : PlayerState{ //base class for all the player's attacks. Most the logic is handled in here.
    public bool input_buffer; //guards from spamming through the string
    public float input_buffer_time = 0.1f; 
    
    public int attack_type; // 0 = light, 1 = heavy
    public int attack_property;

    //the next attack in the string is saved in the queue. The next values are set in the attack state.
    public String queue = "";
    public String next_light = "";
    public String next_heavy = "";
    public String next_reverse_heavy = "";

    //for moving the player forward.
    public float root_motion_distance;
    public float root_motion_time;
    public float root_motion_end_time;

    //values for when to transition into the next attack or go back into the idle state.
    public float next_light_start_time;
    public float next_heavy_start_time;
    float next_attack_time;
    public float animation_end_time;


    public bool face_on_enter = true; //for reverse finishers

    public override void EnterState()
    {   
        base.EnterState();

        player.velocity_component.velocity = new Vector3(); //reset velocity for the root motion
        
        player.FaceAttackDirection();
        
        input_buffer = true; //stops spamming through the string.

        //empty the queue
        queue = "";
        next_attack_time = 0;

        
    }

    public void StringCombo(){ //checks for player input and queues the appropriate attack and then transitions into it. If no attack is queued the player returns to idle after the animation of the attack is fully finished.
       
        if (attack_type == 0 && WorksLongerThan(input_buffer_time)){ //allow inputs to register
            input_buffer = false;    
        }

        if(attack_type == 1 && !player.input_handler.IsHeavyDown()){
            input_buffer = false;
        }

        //queue the next attack. The first input pressed becomes the queued one.
        if (!input_buffer){
            if(player.input_handler.GetInputAction() == "Light Attack" && queue == ""){ //queue light attack
                queue = next_light;
                next_attack_time = next_light_start_time;

            }

            if(player.input_handler.GetInputAction() == "Charging Heavy" && queue == ""){ //queue heavy attack
                if(next_reverse_heavy != "" && player.IsInputBackwards()){
                    queue = next_reverse_heavy;
                }
                else{
                    queue = next_heavy;
                }
                next_attack_time = next_heavy_start_time;
            }
        }

        if(queue != ""){ //transition into the next attack
            if (WorksLongerThan(next_attack_time)){
                state_machine.ChangeState(queue);
                return;
            }
        }

        if(WorksLongerThan(animation_end_time)){ //if the queue is empty, go back to idle.
            state_machine.ChangeState("Idle");
            return;
        }

    }

    public void ApplyRootMotion(float deltaTime){ //moves the player forward without needing to calc velocity.
      
       if(WorksBetween(root_motion_time, root_motion_end_time)){ //get the forward vector in the root motion window.
        Vector3 forward = -player.mesh.GetForwardVector();
        forward.Y = 0; //no vertical movement
        forward = forward.Normalize();
        
        //move the player forward
        float step = root_motion_distance * deltaTime / (root_motion_end_time - root_motion_time);
        player.velocity_component.HandleCollisions(forward * step);
            
        }
    }

    public override void ExitState()
    {
        base.ExitState();

        //reset queue when exiting the state.
        queue = "";
        input_buffer = true;
    }
}