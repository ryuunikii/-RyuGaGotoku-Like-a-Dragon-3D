using System;
using Polyphase;

public class PlayerAttackState : PlayerState{
    public bool input_buffer; //guards from spamming through the string
    public float input_buffer_time = 0.1f; 
    
    public int attack_type; // 0 = light, 1 = heavy
    public int attack_property;
    
    public String queue = "";
    public String next_light = "";
    public String next_heavy = "";

    public float root_motion_distance;
    public float root_motion_time;
    public float root_motion_end_time;
    public float next_light_start_time;
    public float next_heavy_start_time;
    float next_attack_time;
    public float animation_end_time;

   

    public override void EnterState()
    {   
        base.EnterState();

        player.velocity_component.velocity = new Vector3();

        input_buffer = true;

        queue = "";
        next_attack_time = 0;
    }

    public void StringCombo(){
        if (WorksLongerThan(input_buffer_time)){
            input_buffer = false;    
        }

        if (!input_buffer){
            if(player.input_handler.GetInputAction() == "Light Attack" && queue == ""){
                queue = next_light;
                next_attack_time = next_light_start_time;

            }

            if(player.input_handler.GetInputAction() == "Charging Heavy" && queue == ""){
                queue = next_heavy;
                next_attack_time = next_heavy_start_time;
            }
        }

        if(queue != ""){
            if (WorksLongerThan(next_attack_time)){
                state_machine.ChangeState(queue);
                return;
            }
        }

        if(WorksLongerThan(animation_end_time)){
            state_machine.ChangeState("Idle");
            return;
        }

    }

    public void ApplyRootMotion(float deltaTime){
       if(WorksBetween(root_motion_time, root_motion_end_time)){
        Vector3 forward = -player.mesh.GetForwardVector();
        forward.Y = 0;
        forward = forward.Normalize();

        float step = root_motion_distance * deltaTime / (root_motion_end_time - root_motion_time);
        player.velocity_component.HandleCollisions(forward * step);
            
        }
    }

    public override void ExitState()
    {
        base.ExitState();

        queue = "";

        input_buffer = true;
    }
}