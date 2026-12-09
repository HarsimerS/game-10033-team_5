using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    internal class Collision
    {
        // a_[value] is to be treated as player, and b_[value] is to be treated as the object itself
        public static bool Is_Touching_Rect(Vector2 a_pos, Vector2 a_size, Vector2 b_pos, Vector2 b_size)
        {
            return a_pos.X < b_pos.X + b_size.X && a_pos.X + a_size.X > b_pos.X &&
                   a_pos.Y < b_pos.Y + b_size.Y && a_pos.Y + a_size.Y > b_pos.Y;
        }
        // p1, 2, and 3 are the 3 points of the triangle
        public static bool Is_Touching_Triangle(Vector2 rect_pos, Vector2 rect_size, Vector2 p1, Vector2 p2, Vector2 p3)
        {
            // Any corner inside the triangle
            Vector2 topRight = new Vector2(rect_pos.X + rect_size.X, rect_pos.Y);
            Vector2 bottomLeft = new Vector2(rect_pos.X, rect_pos.Y + rect_size.Y);
            Vector2 bottomRight = rect_pos + rect_size;

            if (Point_In_Triangle(rect_pos, p1, p2, p3) || Point_In_Triangle(topRight, p1, p2, p3) || Point_In_Triangle(bottomLeft, p1, p2, p3) || Point_In_Triangle(bottomRight, p1, p2, p3))
                return true;

            // Any triangle point inside the rect
            return Point_In_Rect(p1, rect_pos, rect_size) || Point_In_Rect(p2, rect_pos, rect_size) || Point_In_Rect(p3, rect_pos, rect_size);
        }

        public static bool Point_In_Triangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Side(p, a, b);
            float d2 = Side(p, b, c);
            float d3 = Side(p, c, a);

            bool hasNeg = d1 < 0 || d2 < 0 || d3 < 0;
            bool hasPos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(hasNeg && hasPos); // inside if all on the same side
        }

        public static bool Point_In_Rect(Vector2 p, Vector2 rect_pos, Vector2 rect_size)
        {
            return p.X > rect_pos.X && p.X < rect_pos.X + rect_size.X && p.Y > rect_pos.Y && p.Y < rect_pos.Y + rect_size.Y;
        }

        static float Side(Vector2 p, Vector2 a, Vector2 b)
        {
            return (p.X - b.X) * (a.Y - b.Y) - (a.X - b.X) * (p.Y - b.Y);
        }
    }
}
