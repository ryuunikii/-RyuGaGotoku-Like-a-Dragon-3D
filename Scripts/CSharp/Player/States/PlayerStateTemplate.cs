using System;
using Polyphase;

public class PlayerState : State {
    public Player player;

    public string anim_name = "";
    public bool loop_animation;

    public override void EnterState()
    {
        base.EnterState();

        //set the animation to the one for the current state
        if(player.animation_controller.GetAnimation() != anim_name){ 
            player.animation_controller.SetAnimation(anim_name);
        }
        
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        //play animation
        player.animation_controller.BlendAnimations(deltaTime, loop_animation);
    }


}