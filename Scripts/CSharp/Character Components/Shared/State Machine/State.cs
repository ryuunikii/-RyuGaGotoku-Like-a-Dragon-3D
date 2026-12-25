using Polyphase;

//The base class for any state in a state machine. 
public class State{
    public StateMachine state_machine = null; //Set by the state machine.
    public float state_time = 0; //The state keeps track of time.
    

    //Methods for entering, exiting, and running every frame. These are to be overwritten by the states in a state machine.
    public virtual void EnterState(){}
    public virtual void ExitState(){}
    public virtual void Update(float deltaTime){}
    
    //Starts a timer for the state so that the amount of time passed in a state can be given.
    public void StartStateTime(){
        state_time = Engine.GetTime();
    }

    //returns how much time has passed in the current state.
    public float GetCurrentStateTime(){
        float current_time = Engine.GetTime();

        return current_time - state_time;
    }

    //Checks if the state has been active for longer than the given time
    public bool WorksLongerThan(float time){
        return GetCurrentStateTime() >= time;
    }

    //Checks if the state has been active for less than the given time
    public bool WorksLessThan(float time){
        return GetCurrentStateTime() < time;
    }

    //Checks if the state has been active in between a given time interval. 
    public bool WorksBetween(float start_time, float end_time){
            float time_passed = GetCurrentStateTime();

            return time_passed >= start_time && time_passed <= end_time;
    }
}