using Polyphase;

public class CLightAttack1 : PlayerAttackState{

    public override void EnterState()
    {   
        //animation params
        anim_name = "Light Attack 1";
        loop_animation = false;

        base.EnterState();

        //attack state params
        attack_type = 0;

        next_heavy = "CHeavyAttack2Charge";
        next_light = "CLightAttack2";

        root_motion_distance = 2;
        root_motion_time = 0.1f;
        root_motion_end_time = 0.2f;
        
        next_light_start_time = 0.2f;
        next_heavy_start_time = 0.3f;
        animation_end_time = 0.6f;
        
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        ApplyRootMotion(deltaTime);
        StringCombo();
        

    }
}