using Polyphase;

public class CHeavyAttack2 : PlayerAttackState{
    
     public override void EnterState(){   
        anim_name = "Heavy Attack 2";
        loop_animation = false;

        base.EnterState();

        attack_type = 1;

        next_heavy = "";
        next_light = "";

        root_motion_distance = 0.5f;
        root_motion_time = 0.1f;
        root_motion_end_time = 0.2f;
        
        next_light_start_time = 0;
        next_heavy_start_time = 0.5f;
        animation_end_time = 0.6f;
        
    }

    public override void Update(float deltaTime){
        base.Update(deltaTime);

        ApplyRootMotion(deltaTime);
        StringCombo();
    }
}