using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Polyphase;

//Component that makes it's parent targetable by the player's lock on. 
public class Targetable{
    public static List<Targetable> Targets = new List<Targetable>(); //list containing all targets
    public TargetingTest owner; //parent


    public void Add(){ //Adds the targetable component into the list
        if (!Targets.Contains(this)){ //checks if this current targetable is in the list. If not, add it.
            Targets.Add(this);         
        }   
    }

    public void Remove(){ //removes the targetable from the list (for example when an enemy is dead)
        if (Targets.Contains(this)){ //if the list contains the current targetable, remove it.
            Targets.Remove(this);          
        }
    }

    public Vector3 GetPosition(){ //returns the position of the parent node. 
       return owner.GetWorldPosition(); 
    }
}