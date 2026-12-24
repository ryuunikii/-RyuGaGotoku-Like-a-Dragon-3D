using Polyphase;

public class State
{
    public StateMachine state_machine = null;
    public float state_time = 0;
    
    public virtual void EnterState(){}
    public virtual void ExitState(){}
    public virtual void Update(float deltaTime){}
    
    public void StartStateTime(){
        state_time = Engine.GetTime();
    }

    public float GetCurrentStateTime(){
        float current_time = Engine.GetTime();

        return current_time - state_time;
    }

    public bool WorksLongerThan(float time){
            return GetCurrentStateTime() >= time;
    }

    public bool WorksLessThan(float time){
        return GetCurrentStateTime() < time;
    }

    public bool WorksBetween(float start_time, float end_time){
            float time_passed = GetCurrentStateTime();

            return time_passed >= start_time && time_passed <= end_time;
    }
}