using Polyphase;

public class TargetingTest : Script3D{
    Targetable targetable;

    public override void Start(){
        base.Start();

        targetable = new Targetable();

        targetable.Add();
        targetable.owner = this;
    }
}