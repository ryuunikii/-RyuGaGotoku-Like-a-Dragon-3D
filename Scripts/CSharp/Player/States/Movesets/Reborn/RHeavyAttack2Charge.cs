using System;
using Polyphase;

public class RHeavyAttack2Charge: PlayerChargeAttackState{

    public override void EnterState()
    {   
        //animation params
        anim_name = "Reborn Heavy 2 Windup";
        loop_animation = false;

        base.EnterState();

        //charge state params
        next_attack = "RHeavyAttack2"; //what attack to transition to when done

        min_windup = 0.2f;
        max_windup = 0.5f;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        
        ChargeAttack(deltaTime);
        
    }

   
}