using System.Collections.Generic;
using Polyphase;


//Finite State Machine (FSM) that handles transitioning between different states. The states are provided by the parent.
public class StateMachine{
    Dictionary<string, State> states = new Dictionary<string, State>(); //All states are stored in a dictionary
    State current_node; //the current state

    //state names are stored as strings
    public string current_state = "";
    public string previous_state = "";

    //every state sets it's state machine property to it's state machine and adds itself into the dictionary.
    public void Initialize(string name, State state){
        state.state_machine = this;
        states[name] = state;
    }

    //Runs the update function of the current state. Meant to be run every frame.
    public void Update(float deltaTime){
        if(current_node == null){
            return;
        }

        current_node.Update(deltaTime);
    }

    //Handles transitioning between states. 
    public void ChangeState(string next_state){

        //Safeguards
        if(next_state == null){
            Log.Debug("Next state is null!");
            return;
        }
        if (!states.ContainsKey(next_state)){
            Log.Debug("State machine has no state called" + next_state);
            return;
        }


        if(current_node!= null){ //Exits out of the current state before transitioning
            current_node.ExitState();
        }

        previous_state = current_state;
        current_state = next_state;
        current_node = states[next_state];

        //starts up the transitioned into state.
        current_node.EnterState();
        current_node.StartStateTime();
    }
}

