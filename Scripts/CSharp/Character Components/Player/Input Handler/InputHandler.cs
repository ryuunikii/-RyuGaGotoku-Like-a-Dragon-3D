using System;
using Polyphase;


//Reads and returns player input.
public class InputHandler{
    //Reads the state of the circle pad and returns it as a vector.
    public Vector3 GetInputVector(){
        Vector3 input_vector = new Vector3();

        input_vector.X = Input.GetGamepadAxis((int)Gamepad.AxisLX);
        input_vector.Z = -Input.GetGamepadAxis((int)Gamepad.AxisLY);
        
        if((float)input_vector.Length2() > 0.15){
            input_vector.Normalize();
        }
        else{
            input_vector = new Vector3();
        }
        return input_vector;
    }

    //returns a different string depending on what input is being pressed. 
    public String GetInputAction(){ 
        if (Input.IsGamepadReleased((int)Gamepad.Y) || Input.IsKeyReleased(Key.Q)){//The attacking inputs only return when the button is released to allow for charged attacks. 
            return "Light Attack";
        }
        if (Input.IsGamepadReleased((int)Gamepad.X) || Input.IsKeyReleased(Key.E)) {
            return "Heavy Attack";   
        }
        if (Input.IsGamepadPressed((int)Gamepad.B) || Input.IsKeyPressed(Key.Space)){
            return "Quickstep";           
        }
        if (Input.IsGamepadPressed((int)Gamepad.A)){
            return "Grab";
        }
        if (Input.IsGamepadDown((int)Gamepad.Y) || Input.IsKeyDown(Key.Q) ){
            return "Charging Light";
        }
        if (Input.IsGamepadDown((int)Gamepad.X) || Input.IsKeyDown(Key.E)){
            return "Charging Heavy";
        }

        if (Input.IsGamepadPressed((int)Gamepad.Up) || Input.IsKeyPressed(Key.Up)){
            return "Style Switch";
        }

        return "";
    }
    
    public bool IsChargingHeavy(){
        return (bool)Input.IsGamepadDown((int)Gamepad.X) || Input.IsKeyDown(Key.E);
    }
    
    //Checks if the player is guarding by returning the state of the input.
    public bool IsGuarding(){
        return Input.IsKeyDown(Key.ControlL)|| Input.IsGamepadDown((int)Gamepad.L1);
    }
    //checks if the player is locked on by returning the state of the input.
    public bool IsLockedOn(){
        return Input.IsKeyDown(Key.ShiftL) || Input.IsGamepadDown((int)Gamepad.R1);
    }

    public bool IsHeavyDown(){
        return Input.IsGamepadDown((int)Gamepad.X) || Input.IsKeyDown(Key.E);
    }
}