using Polyphase;

public class PlayerState : State {
    public Player player;

    public override void EnterState()
    {
        base.EnterState();

        player = Player.Instance;
    }
}