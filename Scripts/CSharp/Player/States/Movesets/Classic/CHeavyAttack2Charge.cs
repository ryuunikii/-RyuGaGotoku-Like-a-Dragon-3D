using System;
using Polyphase;

public class CHeavyAttack2Charge: PlayerChargeAttackState{

    public override void EnterState()
    {   
        //animation params
        anim_name = "Heavy Attack 2 Windup";
        loop_animation = false;

        base.EnterState();

        //charge state params
        next_attack = "CHeavyAttack2"; //what attack to transition to when done

        min_windup = 0.3f;
        max_windup = 0.65f;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        
        ChargeAttack(deltaTime);
        
    }

   
}