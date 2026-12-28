    using System;
    using Polyphase;

    //Handles horizontal movement and any calculation to come with it (speeding up, slowing down etc.)
    public class VelocityComponent{

        //Speed values to be set by parent. 
        public float max_speed = 0;
        public float acceleration = 0;
        public float decceleration = 0;

        
        public Vector3 velocity = new Vector3(0, 0, 0);
        
        Script3D parent;
        Primitive3D collider;

        //called by parent to create a new velocity component.
        public VelocityComponent(Script3D par, Primitive3D col){
            parent = par;
            collider = col;
        }


        //Moves velocity towards the given direction * max speed. 
        public Vector3 Accelerate(Vector3 direction, float deltaTime){
            float t = 1f - (float)Math.Exp(-acceleration * deltaTime); //We need this because if we used acceleration * delta for the calculating it would overshoot at low framerates.
            velocity.X = Maths.Lerp(velocity.X, direction.X * max_speed, t);
            velocity.Z = Maths.Lerp(velocity.Z, direction.Z * max_speed, t);

            velocity.X = Mathf.Clamp(velocity.X, -max_speed, max_speed);
            velocity.Z = Mathf.Clamp(velocity.Z, -max_speed, max_speed);
            
            return velocity;
        }

        //Decreases velocity towards 0. Same premise as the acceleration function. 
        public Vector3 Deccelerate(float deltaTime){
            float f = (float)Math.Exp(-decceleration * deltaTime);

            velocity.X = velocity.X * f;
            velocity.Z = velocity.Z * f;

            return velocity;
        }

        //Moves the parent while stopping and sliding along walls.
        public void HandleCollisions(Vector3 dif){
            Vector3 start = collider.GetWorldPosition();
            float limit = (float)0.05; //gap between parent and wall

            //how much the parent has already moved in the current frame
            float total_x = 0f;
            float total_y = 0f;
            float total_z = 0f;

            //how much there is left for the parent to move. Starts as the full movement
            float remainder_x = dif.X;
            float remainder_y = dif.Y;
            float remainder_z = dif.Z;
            

            //move until the parent hits something (such as a wall), slide along side it and try again. Up to 3 passes to handle corners.
            for(int i = 0; i < 3; i++){
                //length of the movement still left.
                float length = (float)Math.Sqrt(remainder_x * remainder_x + remainder_y * remainder_y + remainder_z * remainder_z);
                if (length < 0.0001f){ //if it's 0, the movement is already completed.
                    break;
                }
                
                Vector3 from = new Vector3(start.X + total_x, start.Y + total_y, start.Z + total_z); //the parent's current position
                Vector3 to = new Vector3(from.X + remainder_x, from.Y + remainder_y, from.Z + remainder_z); //the parent's destination

                //sweep the collider with the parent's current position and destination. 
                HitResult result = parent.GetWorld().SweepTest(collider, from, to, 0xFF);


                //wall normal (flattened to the horizontal plane).
                float nx = 0f;
                float nz = 0f;
                bool hit_wall = false;

                if(result.HitNode != null){
                    nx = result.HitNormal.X;
                    nz = result.HitNormal.Z;

                    float n_length = (float)Math.Sqrt(nx * nx + nz * nz);
                    if(n_length >= 0.001f)
                    {
                        nx /= n_length;
                        nz /= n_length;

                        hit_wall = true;
                    }
                }

                if (!hit_wall){ //No wall is in the way: continue the movement fully and then stop.
                    total_x += remainder_x;
                    total_y += remainder_y;
                    total_z += remainder_z;

                    break;
                }


                //move up the wall and stop at the previously set limit. Backing off along the path instead of pushing out along the normal avoids shoving the object backwards.
                float travel = Math.Max(result.HitFraction - limit / length, 0f);
                total_x += remainder_x * travel;
                total_y += remainder_y * travel;
                total_z += remainder_z * travel;

                //slide with what wasn't traveled.
                float left = 1f - result.HitFraction;
                remainder_x *= left;
                remainder_y *= left;
                remainder_z *= left;

                //take the leftover movement and remove the part pointing into the wall.
                float dot = remainder_x * nx + remainder_z * nz;
                if(dot < 0f){
                    remainder_x -= nx * dot;
                    remainder_z -= nz * dot;    
                }

                float velocity_dot = velocity.X * nx + velocity.Z * nz;
                if(velocity_dot < 0f)
                {
                    velocity.X -= nx * velocity_dot;
                    velocity.Z -= nz * velocity_dot;
                }
            }

            Vector3 pos = parent.GetWorldPosition();
            parent.SetWorldPosition(new Vector3(pos.X + total_x, pos.Y + total_y, pos.Z + total_z));
        }
        
        //Call once per frame after Accelerate/Deccelerate to move the parent. Y is 0 as there is no vertical movement.
        public void Move(float deltaTime){
            HandleCollisions(new Vector3(velocity.X * deltaTime, 0, velocity.Z * deltaTime));
        }
    }
