using System;
using Polyphase;

public class Moving : PlayerState{

    public override void EnterState()
    {   
        anim_name = "Running";
        
        base.EnterState();
    }
    public override void Update(float deltaTime)
    {
        

        base.Update(deltaTime);

        player.velocity_component.velocity =  player.velocity_component.Accelerate(player.GetOrbitingInput(player.input_direction.Normalize()), deltaTime);

        player.RotateMesh();
        
        if(Math.Sqrt(player.input_direction.Length2()) <= 0.15){
            state_machine.ChangeState("Idle");
        }
    }
}