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


        //turn the player towards the target (if there is one)
        if(player.locked_on && player.target != null){
            FaceTarget(deltaTime);
        }
        
        //state transitions
        if (!player.input_handler.IsGuarding()){
            state_machine.ChangeState("Idle");
        }
    }

    void FaceTarget(float delta_time){
        if(!player.locked_on || player.target == null){ //safeguard
            return;    
        }
        
        Vector3 direction = player.target.GetPosition() - player.GetWorldPosition(); //Horizontal direction from player to target
        direction.Y = 0;

        float target_yaw = (float)Math.Atan2(direction.X, direction.Z) * 57.29579f; //get the yaw and convert into degrees

        float current_yaw = player.mesh.GetRotation().Y;

        //always get the shortest distance so the player doesn't end up rotating the long way around
        float difference = target_yaw - current_yaw;
        while(difference > 180){
            difference -= 360;
        }
        while(difference < -180){
            difference += 360;
        }

        //rotate the mesh. Framerate independent.
        float t = 1f - (float)Math.Exp(-15 * delta_time);
        player.mesh.SetRotation(new Vector3(0, current_yaw + difference * t, 0));
    }
}