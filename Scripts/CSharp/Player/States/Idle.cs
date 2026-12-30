using System;
using Polyphase;

public class Idle : PlayerState{

    public override void EnterState()
    {   
        //animation params
        anim_name = "Idle"; 
        loop_animation = true;
        base.EnterState();

       
    }
    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        //smoothly stop the player movement
        player.velocity_component.velocity = player.velocity_component.Deccelerate(deltaTime);

        if (player.locked_on){
            player.FaceTarget(deltaTime);
        }
        
        //state transitions
        if(Math.Sqrt(player.input_direction.Length2()) > 0.15){ //transition into the moving state if there's input from the circle stick.
            state_machine.ChangeState("Moving");
            return;
        }

        if(player.input_handler.GetInputAction() == "Quickstep"){
            state_machine.ChangeState("Quickstep");
            return;
        }
        if(player.input_handler.GetInputAction() == "Light Attack"){
            if(player.style == "Classic"){
                state_machine.ChangeState("CLightAttack1");
            }
             if(player.style == "Reborn"){
                state_machine.ChangeState("RLightAttack1");
            }
            
            return;
        }

        if (player.input_handler.IsGuarding()){
            state_machine.ChangeState("Guarding");
            return;
        }

        if(player.input_handler.GetInputAction() == "Style Switch"){
            state_machine.ChangeState("StyleSwitch");
        }
    }
}