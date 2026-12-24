using System.Collections.Generic;
using Polyphase;

public class StateMachine
{
    Dictionary<string, State> states = new Dictionary<string, State>();
    State current_node;

    public string current_state = "";
    public string previous_state = "";

    public void Initialize(string name, State state){
        state.state_machine = this;
        states[name] = state;
    }

    public void Update(float deltaTime){
        if(current_node == null){
            return;
        }

        current_node.Update(deltaTime);
    }

    public void ChangeState(string next_state){
      if(next_state == null){
            Log.Debug("Next state is null!");
            return;
        }

        if (!states.ContainsKey(next_state)){
            Log.Debug("State machine has no state called" + next_state);
            return;
        }

        if(current_node!= null){
            current_node.ExitState();
        }

        previous_state = current_state;
        current_state = next_state;
        current_node = states[next_state];

        current_node.EnterState();
        current_node.StartStateTime();
    }
}

