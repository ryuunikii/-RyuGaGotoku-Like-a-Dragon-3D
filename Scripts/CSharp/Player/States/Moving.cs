using System;
using Polyphase;

public class Moving : PlayerState{

    public override void EnterState()
    {   
        //animation params
        anim_name = "Running";
        loop_animation = true;

        base.EnterState();
    }
    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        //move the player
        player.velocity_component.velocity =  player.velocity_component.Accelerate(player.GetOrbitingInput(player.input_direction.Normalize()), deltaTime);

        //rotate the mesh so it faces the correct direction
        if (player.locked_on){
            player.FaceTarget(deltaTime);
        }
        else{
             player.RotateMesh(); 

        }
        //State transitions
        if(Math.Sqrt(player.input_direction.Length2()) <= 0.15){ //transition into idle if there's no input from the circle stick.
            state_machine.ChangeState("Idle");
            return;
        }

        if(player.input_handler.GetInputAction() == "Quickstep"){ //
            state_machine.ChangeState("Quickstep");
            return;
        }

        if (player.input_handler.IsGuarding()){
            state_machine.ChangeState("Guarding");
            return;
        }

        if(player.input_handler.GetInputAction() == "LightAttack"){
            state_machine.ChangeState("CLightAttack1");
            
            return;

           
        }
    }
}