using System;
using Polyphase;

public class Guarding : PlayerState{

    float guard_health = 100;

    public override void EnterState()
    {
        anim_name = "Guarding";
        loop_animation = true;

        base.EnterState();       
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        //smoothly stop the player movement
        player.velocity_component.velocity = player.velocity_component.Deccelerate(deltaTime);

        //turn the player towards the target (if there is one)
        if(player.locked_on && player.target != null){
            player.FaceTarget(deltaTime);
        }

        //state transitions
        if (!player.input_handler.IsGuarding()){
            state_machine.ChangeState("Idle");
        }
    }

    
}