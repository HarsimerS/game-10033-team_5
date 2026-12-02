// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    public class Game
    {
        // Spawn position of the player once game starts
        Player player = new Player(new Vector2(320, 180));

        Walls[] walls =
        {
            // x-position, y-position, width, height, wall-color
            // consider the position to be the top left corner of the rectangle
            // each new line is another wall
            new Walls(160, 300, 200, 50, Color.Green),
        };

        public void Setup()
        {
            Window.SetSize(640, 360);
            Window.SetTitle("Platformer");
            player.Setup(this);
        }

        public void Update()
        {
            Window.ClearBackground(Color.Black);
            for (int i = 0; i < walls.Length; i++)
            {
                walls[i].Update();
            }
            player.Update(Time.DeltaTime);
        }
        public Array Get_Walls()
        {
            return walls;
        }
    }

}
