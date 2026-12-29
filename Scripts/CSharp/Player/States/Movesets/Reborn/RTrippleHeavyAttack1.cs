using Polyphase;

public class RTrippleHeavyAttack1 : PlayerAttackState{
    
     public override void EnterState(){   
        
        //animation params
        anim_name = "Reborn Tripple Heavy 2";
        loop_animation = false;

        base.EnterState();

        //attack state params
        attack_type = 1;

        next_heavy = "";
        next_light = "";

        root_motion_distance = 2f;
        root_motion_time = 0.3f;
        root_motion_end_time = 0.6f;
        
        next_light_start_time = 0;
        next_heavy_start_time = 0;
        animation_end_time = 0.9f;
        
    }

    public override void Update(float deltaTime){
        base.Update(deltaTime);

        ApplyRootMotion(deltaTime);
        StringCombo();
    }

    public override void ExitState(){
        player.heavy_charge_amount = 0; //reset heavy charge
    }
}