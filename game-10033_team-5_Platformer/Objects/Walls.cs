using System.Numerics;

namespace MohawkGame2D
{
    internal class Walls
    {
        public Vector2 position;
        public Vector2 size;
        Color _color;
        public Walls(float x, float y, float width, float height, Color? color = null)
        {
            position = new Vector2(x, y);
            size = new Vector2(width, height);
            _color = color ?? Color.Green;
        }
        public void Update()
        {
            draw_self();
        }
        public void draw_self()
        {
            Draw.LineSize = 0;
            Draw.FillColor = _color;
            Draw.Rectangle(position.X, position.Y, size.X, size.Y);
        }
        public bool is_touching(Vector2 player_pos, Vector2 player_size)
        {
            return player_pos.X < position.X + size.X && player_pos.X + player_size.X > position.X &&
                   player_pos.Y < position.Y + size.Y && player_pos.Y + player_size.Y > position.Y;
        }
    }
}
