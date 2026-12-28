using System;
using Polyphase;

public class CHeavyAttack2Charge: PlayerState{

    String next_attack = "CHeavyAttack2";
    public float min_windup = 0.35f;
    public float max_charge = 1;
    float charge;
    bool paused;

    public override void EnterState()
    {   
        anim_name = "Heavy Attack 2 Windup";
        loop_animation = false;
        base.EnterState();

        player.velocity_component.velocity = new Vector3();
        charge = 0;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        
        charge += deltaTime;
        charge = Math.Clamp(charge, 0, max_charge);
            
        bool charging = player.input_handler.IsChargingHeavy();

        if (WorksLongerThan(min_windup)){
            player.mesh.SetAnimationPaused(true);

            //turn the player towards the target (if there is one)
            if(player.locked_on && player.target != null){
                player.FaceTarget(deltaTime);
            }
            
            if(!charging){
                player.heavy_charge_amount = Math.Min(charge/max_charge, 1);
            
                state_machine.ChangeState(next_attack);
            
            }
            
        }
        
    }

    public override void ExitState()
    {
        base.ExitState();

        player.mesh.SetAnimationPaused(false);
    }
}