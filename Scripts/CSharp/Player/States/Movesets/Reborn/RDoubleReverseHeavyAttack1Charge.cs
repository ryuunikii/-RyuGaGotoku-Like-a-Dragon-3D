using System;
using Polyphase;

public class RDoubleReverseHeavyAttack1Charge: PlayerChargeAttackState{

    public override void EnterState()
    {   player.is_reverse = true;

        //animation params
        anim_name = "Reborn Double Reverse Heavy 1 Windup";
        loop_animation = false;
        

        base.EnterState();

        //charge state params
        next_attack = "RDoubleReverseHeavyAttack1"; //what attack to transition to when done

        min_windup = 0.1f;
        max_windup = 0.5f;

        
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        
        ChargeAttack(deltaTime);
        
    }
   
}