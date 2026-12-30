using Polyphase;

public class RReverseHeavyAttack2 : PlayerAttackState{
    
     public override void EnterState(){   
        
        player.is_reverse = true;
        
        //animation params
        anim_name = "Reborn Reverse Heavy 2";
        loop_animation = false;

        base.EnterState();

        //attack state params
        attack_type = 1;
        

        next_heavy = "RDoubleReverseHeavyAttack1Charge";
        next_light = "";

        root_motion_distance = 3f;
        root_motion_time = 0.1f;
        root_motion_end_time = 0.2f;
        
        next_light_start_time = 0;
        next_heavy_start_time = 0.3f;
        animation_end_time = 0.6f;
        
    }

    public override void Update(float deltaTime){
        base.Update(deltaTime);

        ApplyRootMotion(deltaTime);
        StringCombo();
    }

    public override void ExitState(){
        player.heavy_charge_amount = 0; //reset heavy charge
        player.is_reverse = false;
    }
}