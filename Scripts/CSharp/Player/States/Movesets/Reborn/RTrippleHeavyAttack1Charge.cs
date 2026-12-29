using System;
using Polyphase;

public class RTrippleHeavyAttack1Charge: PlayerChargeAttackState{

    public override void EnterState()
    {   
        //animation params
        anim_name = "Reborn Tripple Heavy 2 Windup";
        loop_animation = false;

        base.EnterState();

        //charge state params
        next_attack = "RTrippleHeavyAttack1"; //what attack to transition to when done

        min_windup = 0.1f;
        max_windup = 0.5f;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        
        ChargeAttack(deltaTime);
        
    }

   
}