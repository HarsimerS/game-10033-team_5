using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Player(Vector2 _spawn_pos)
    {
        private Game? _game;
        Vector2 spawn_pos = _spawn_pos;
        Vector2 position = new Vector2(0f, 0f); // The current position of player on the map
        const float SIZE = 10f; // Size of player box
        const float MAX_Y_FORCE = 600f; // The max falling speed (pixels per second)
        const float MAX_X_FORCE = 200f; // The max horizontal speed (pixels per second)
        public float x_accel = 1200f; // How fast the player speeds up with input
        public float x_deccel = 1600f; // How fast the player slows down without input
        public float grav_accel = 1200f; // How fast the player falls in the air
        public float jump_force = 350f;
        bool isGrounded = false;
        public Vector2 vel = new Vector2(0f, 0f); // The current velocity of the player

        public void Setup(Game game_reference)
        {
            _game = game_reference;
            position = spawn_pos;
            vel = Vector2.Zero;
        }
        public void Update(float deltaTime) // runs every frame
        {
            if (PlayerControls.Get_Jump())
            {
                Jump();
            }
            FixedUpdate(deltaTime);

            // Draw after moving so the rectangle matches the new position
            Draw.FillColor = Color.White;
            Draw.Rectangle(position.X, position.Y, SIZE, SIZE);
        }
        // Physics calculations
        void FixedUpdate(float deltaTime)
        {
            Vector2 playerSize = new Vector2(SIZE, SIZE);
            Apply_Move(deltaTime);
            if (_game != null)
            {
                foreach (Walls wall in _game.Get_Walls())
                {
                    if (wall.is_touching(position, playerSize))
                    {
                        if (vel.X > 0) position.X = wall.position.X - SIZE;
                        else if (vel.X < 0) position.X = wall.position.X + wall.size.X;
                        vel.X = 0;
                    }
                }
            }
            // Tracks if the space bar is held while jumping, and if not, cuts the y-momentum to
            // give the feeling of a short hop
            if (!PlayerControls.Hold_Space() && isGrounded == false && vel.Y < 0)
            {
                float current_y = vel.Y;
                float new_y = current_y / 5f;
                vel.Y = new_y;
            }

            Apply_Grav(deltaTime);

            if (_game != null)
            {
                foreach (Walls wall in _game.Get_Walls())
                {
                    if (wall.is_touching(position, playerSize))
                    {
                        if (vel.Y > 0) // Falling onto top of floor
                        {
                            position.Y = wall.position.Y - SIZE;
                            isGrounded = true;
                        }
                        else if (vel.Y < 0) // Hitting bottom of wall
                        {
                            position.Y = wall.position.Y + wall.size.Y;
                        }
                        vel.Y = 0;
                    }
                }
                foreach (Platform platforms in _game.Get_Platforms())
                {
                    if (platforms.is_touching(position, playerSize))
                    {
                        if (vel.Y > 0)
                        {
                            position.Y = platforms.position.Y - SIZE;
                            isGrounded = true;
                        }
                        else if (vel.Y < 0)
                        {
                            position.Y = platforms.position.Y - SIZE;
                        }
                        vel.Y = 0;
                    }
                }


                // Touching any spike sends the player back to spawn
                foreach (Spike spike in _game.Get_Spikes())
                {
                    if (Collision.Is_Touching_Triangle(position, playerSize, spike.p1, spike.p2, spike.p3))
                    {
                        Respawn();
                    }
                }
            }
        }
        void Apply_Grav(float deltaTime)
        {
            vel.Y = Math.Min(vel.Y + grav_accel * deltaTime, MAX_Y_FORCE);
            position.Y += vel.Y * deltaTime;
            isGrounded = false;
        }
        void Apply_Move(float deltaTime)
        {
            float move_input = PlayerControls.Get_Dir();
            if (move_input != 0)
            {
                vel.X += move_input * x_accel * deltaTime;
                vel.X = Math.Clamp(vel.X, -MAX_X_FORCE, MAX_X_FORCE);
            }
            else
            {
                // Slow down towards 0 without overshooting
                float slow = x_deccel * deltaTime;
                if (Math.Abs(vel.X) <= slow) vel.X = 0;
                else vel.X -= Math.Sign(vel.X) * slow;
            }
            position.X += vel.X * deltaTime;
        }

        public void Jump()
        {
            if (isGrounded)
            {
                vel.Y = -jump_force;
                isGrounded = false;
            }
        }
        public bool Is_Grounded()
        {
            return isGrounded;
        }
        public void Respawn()
        {
            position = spawn_pos;
            vel = Vector2.Zero;
        }
    }
}