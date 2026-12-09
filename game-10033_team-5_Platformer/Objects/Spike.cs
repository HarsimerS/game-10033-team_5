using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    internal class Spike
    {
        public Vector2 p1;
        public Vector2 p2;
        public Vector2 p3;
        Color _color;

        public Spike(Vector2 point1, Vector2 point2, Vector2 point3, Color? color = null)
        {
            p1 = point1;
            p2 = point2;
            p3 = point3;
            _color = color ?? Color.Red;
        }
        public void Setup()
        {

        }
        public void Update()
        {
            draw_self();
        }
        public void draw_self()
        {
            Draw.LineSize = 0;
            Draw.FillColor = _color;
            Draw.Triangle(p1, p2, p3);
        }

    }
}
