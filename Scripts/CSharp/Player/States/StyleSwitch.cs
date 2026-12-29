using System.Runtime.CompilerServices;
using Polyphase;

public class StyleSwitch : PlayerState{

    float length = 0.5f;
    public override void EnterState()
    {
        if(player.style == "Classic"){
            anim_name = "Switch into Reborn";
        }
        else{
            anim_name = "Switch into Classic";
        }

        loop_animation = false;

        base.EnterState();

        ChangeStyle();

    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);

        if (WorksLongerThan(length)){
            state_machine.ChangeState("Idle");
        }
    }
    void ChangeStyle(){
        if(player.style == "Classic"){
            player.style = "Reborn";
        }
        else{
            player.style = "Classic";
        }
    }
}