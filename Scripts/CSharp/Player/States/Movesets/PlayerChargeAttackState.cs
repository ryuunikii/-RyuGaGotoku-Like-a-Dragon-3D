using System;
using Polyphase;

public class PlayerChargeAttackState : PlayerState{
    public String next_attack; //what attack to transition to when done
    
    //when to transition into the attack & when to hold the last frame.
    public float min_windup;
    public float max_windup;

    //how much the camera zooms
    public float zoom_amount = 0.15f;

    public float charge;
    public float max_charge = 1;


    public override void EnterState()
    {
        base.EnterState();
        
        player.FaceAttackDirection();

        charge = 0; //reset the charge
    }
    public void ChargeAttack(float deltaTime){ //charges the heavy attack and holds on the last frame until input is released.
        charge += deltaTime;
        charge = Math.Clamp(charge, 0, max_charge);

        player.camera_zoom = 1f - zoom_amount * (charge/max_charge); //zoom the camera slightly
            
        bool charging = player.input_handler.IsChargingHeavy(); //check if the input for the heavy attack is held.

        if (WorksLongerThan(max_windup)){ //freeze on the last frame of the animation (if the input is held longer than the length of the animation)
            charging = false;
            player.mesh.SetAnimationPaused(true);
        }

        if (WorksLongerThan(min_windup)){    
            //turn the player towards the target (if there is one)
            if(player.locked_on && player.target != null){
                player.FaceTarget(deltaTime);
            }

            if(!charging){ //set the player's charged value to the current one and transition into the attack.
                player.heavy_charge_amount = Math.Min(charge/max_charge, 1);
            
                state_machine.ChangeState(next_attack);
            
            }
            
        }  
    }

     public override void ExitState()
    {   
        base.ExitState();

        //reset the zoom and resume animations
        player.camera_zoom = 1;
        player.mesh.SetAnimationPaused(false);
    }
    
}