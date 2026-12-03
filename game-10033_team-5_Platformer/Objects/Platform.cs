using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Platform(Vector2 _start_pos, Vector2 _end_pos, float _speed, Vector2 _size, Color? _color = null)
    {
        Color color = _color ?? Color.Green;
        Vector2 size = _size;
        Vector2 start_pos = _start_pos;
        Vector2 end_pos = _end_pos;
        public Vector2 position = _start_pos;
        float speed = _speed;
        float t = 0f; // progress from 0.0 to 1.0
        bool back = false;

        public void Setup()
        {

        }
        public void Update(float deltaTime)
        {
            float totalDistance = Vector2.Distance(start_pos, end_pos);
            if (totalDistance == 0)
            {
                return;
            }

            float step = (speed * deltaTime) / totalDistance;

            if (!back)
            {
                t += step;
                if (t >= 1f)
                {
                    t = 1f;
                    back = true;
                }
            }
            else
            {
                t -= step;
                if (t <= 0f)
                {
                    t = 0f;
                    back = false;
                }
            }
            float smoothT = t * t * (3f - 2f * t);
            position = Vector2.Lerp(start_pos, end_pos, smoothT);

            draw_self();
        }

        public void draw_self()
        {
            Draw.LineSize = 0;
            Draw.FillColor = color;
            Draw.Rectangle(position.X, position.Y, size.X, size.Y);
        }
        public bool is_touching(Vector2 player_pos, Vector2 player_size)
        {
            return Collision.Is_Touching_Rect(player_pos, player_size, position, size);
        }
    }
}
