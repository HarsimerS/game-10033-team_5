using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    internal class PlayerControls
    {
        public static float Get_Dir()
        {
            return Input.GetAxis(KeyboardKey.A, KeyboardKey.D);
        }
        public static bool Get_Jump()
        {
            return Input.IsKeyboardKeyPressed(KeyboardKey.Space) || Input.IsKeyboardKeyPressed(KeyboardKey.W);
        }
        public static bool Hold_Space()
        {
            return Input.IsKeyboardKeyDown(KeyboardKey.Space) || Input.IsKeyboardKeyDown(KeyboardKey.W);
        }
        public static bool Get_FastFall()
        {
            return Input.IsKeyboardKeyPressed(KeyboardKey.Down) || Input.IsKeyboardKeyPressed(KeyboardKey.S);
        }
    }
}
