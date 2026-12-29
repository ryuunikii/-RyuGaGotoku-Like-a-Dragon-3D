using Polyphase;

public class RLightAttack1 : PlayerAttackState{

    public override void EnterState()
    {   
        //animation params
        anim_name = "Reborn Light Attack 1";
        loop_animation = false;

        base.EnterState();

        //attack state params
        attack_type = 0;

        next_heavy = "RHeavyAttack2Charge";
        next_reverse_heavy = "RReverseHeavyAttack2Charge";
        next_light = "";

        root_motion_distance = 3;
        root_motion_time = 0.1f;
        root_motion_end_time = 0.2f;
        
        next_light_start_time = 0.2f;
        next_heavy_start_time = 0.3f;
        animation_end_time = 0.6f;

        if (face_on_enter){
            player.FaceAttackDirection();
        }
        
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        ApplyRootMotion(deltaTime);
        StringCombo();
        

    }
}