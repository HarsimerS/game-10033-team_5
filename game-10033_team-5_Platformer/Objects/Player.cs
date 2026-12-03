using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Player(Vector2 _spawn_pos)
    {
        Vector2 spawn_pos = _spawn_pos;
        Vector2 position = new Vector2(0f, 0f); // The current position of player on the map
        const float SIZE = 10f; // Size of player box
        const float MAX_Y_FORCE = 600f; // The max falling speed (pixels per second)
        const float MAX_X_FORCE = 200f; // The max horizontal speed (pixels per second)
        public float x_accel = 1200f; // How fast the player speeds up with input
        public float x_deccel = 1600f; // How fast the player slows down without input
        public float grav_accel = 900f; // How fast the player falls in the air
        public float jump_force = 350f;
        public float ground_y = 300f; // Temporary floor until collision is added
        public Vector2 vel = new Vector2(0f, 0f); // The current velocity of the player

        public void Setup()
        {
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

            // Temporary floor line
            Draw.LineColor = Color.White;
            Draw.Line(0, ground_y + SIZE, Window.Width, ground_y + SIZE);
        }
        // Physics calculations
        void FixedUpdate(float deltaTime)
        {
            Vector2 playerSize = new Vector2(SIZE, SIZE);

            // Horizontal: move, then push out of any wall we ran into
            Apply_Move(deltaTime);
            if (_game != null)
            {
                foreach (Walls wall in _game.Get_Walls())
                {
                    if (wall.is_touching(position, playerSize))
                    {
                        if (vel.X > 0) position.X = wall.position.X - SIZE;               // hit left side
                        else if (vel.X < 0) position.X = wall.position.X + wall.size.X;   // hit right side
                        vel.X = 0;
                    }
                }
            }
            Apply_Grav(deltaTime);

            // Update player position
            position += vel * deltaTime;

            // Stop at the floor
            if (position.Y > ground_y)
            {
                position.Y = ground_y;
                vel.Y = 0;
            }
        }
        void Apply_Grav(float deltaTime)
        {
            if (!Is_Grounded())
            {
                vel.Y += grav_accel * deltaTime;
                vel.Y = Math.Min(vel.Y, MAX_Y_FORCE); // Clamp falling speed
            }
            else if (vel.Y > 0)
            {
                vel.Y = 0;
            }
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
            if (Is_Grounded())
            {
                vel.Y = -jump_force;
            }
        }
        public bool Is_Grounded()
        {
            return position.Y >= ground_y; // Replace with real collision later
        }
    }
}