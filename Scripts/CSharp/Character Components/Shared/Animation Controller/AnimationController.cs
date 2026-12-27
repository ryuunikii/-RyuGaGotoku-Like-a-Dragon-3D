using System;
using Polyphase;


//handles blending and switching animations. 
public class AnimationController{
    
    String current_animation = "";
    String old_animation = "";
    float blend_time;
    public SkeletalMesh3D mesh;

    public void SetAnimation(String animation_name){//Sets the current animation and stops the previous one. 
        if(old_animation != "" && old_animation != animation_name){
            mesh.StopAnimation(old_animation);
        }

        old_animation = current_animation;
        current_animation = animation_name;
        blend_time = 0;
    }

    public void BlendAnimations(float deltaTime, bool loop){

        if(current_animation == ""){
            return;
        }

       blend_time = blend_time + deltaTime;
       float t = (float)Math.Min(blend_time/0.15, 1); 

       if(old_animation != "" && old_animation != current_animation){
            if(t < 1){
                mesh.PlayAnimation(old_animation, 0, loop, 1, 1);    
            }
            else{
                mesh.StopAnimation(old_animation);
                old_animation = "";
            }
        }

        mesh.PlayAnimation(current_animation, 1, loop, 1, t);
    }

    public String GetAnimation(){
        return current_animation;
    }


    
}