using System;
using Polyphase;

public class Idle : PlayerState{


    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        player.velocity_component.velocity = player.velocity_component.Deccelerate(deltaTime);
        
        if(Math.Sqrt(player.input_direction.Length2()) > 0.15){
            state_machine.ChangeState("Moving");
        }
    }
}