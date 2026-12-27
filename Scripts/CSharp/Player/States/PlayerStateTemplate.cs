using Polyphase;

public class PlayerState : State {
    public Player player;

    public string anim_name = "";
    public override void EnterState()
    {
        base.EnterState();

        player = Player.Instance;

        if(player.animation_controller.GetAnimation() != anim_name){
            player.animation_controller.SetAnimation(anim_name);
        }
        
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        player.animation_controller.BlendAnimations(deltaTime, true);
    }
}