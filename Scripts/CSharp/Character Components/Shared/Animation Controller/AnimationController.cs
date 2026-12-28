using System;
using Polyphase;


//handles blending and switching animations. 
public class AnimationController{
    
    String current_animation = "";
    String old_animation = "";
    bool current_loop;
    bool old_loop;
    bool started;
    bool blending;
    float blend_time;

    public SkeletalMesh3D mesh;

    public void SetAnimation(String animation_name){//Sets the current animation and stops the previous one. 
        if(old_animation != "" && old_animation != animation_name){
            mesh.StopAnimation(old_animation);
        }

        old_animation = current_animation;
        current_animation = animation_name;
        blend_time = 0;
        started = false;
        blending = true;
    }

    public void BlendAnimations(float deltaTime, bool loop){

        if(current_animation == "" || !blending){
            return;
        }

        if (!started){
            started = true;
            current_loop = loop;
        }

        if(old_animation != "" && old_animation != current_animation){
            mesh.PlayAnimation(old_animation, 0, old_loop, 1, 1);
        }
        if (!loop){
            mesh.PlayAnimation(current_animation, 1, false, 1, 1);
            if(old_animation != ""){
                mesh.StopAnimation(old_animation);
                old_animation = "";
                blending = false;
                return;
            }
        }
        blend_time = blend_time + deltaTime;
        float t = (float)Math.Min(blend_time/0.15, 1); 
        mesh.PlayAnimation(current_animation, 1, true, 1, t);
        
        if( t >= 1){
            if(old_animation!= "" && old_animation != current_animation){
               mesh.StopAnimation(old_animation);
            }
            old_animation = "";
            blending = false;
        }
    }

    public String GetAnimation(){
        return current_animation;
    }


    
}