// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    public class Game // Game is treated as the "Level Builder"
    {
        // Spawn position of the player once game starts
        Player player = new Player(new Vector2(320, 180));

        Platform[] platforms =
        {
            // start-pos, end-pos, speed, size
            new Platform(new Vector2(0, 280), new Vector2(300, 280), 120f, new Vector2(70, 10)),
        };
        Spike[] spikes =
        {
            // point1, point2, point3, color
            // each new line is another spike
            new Spike(new Vector2(170, 300), new Vector2(180, 285), new Vector2(190, 300)),
        };
        Walls[] walls =
        {
            // x-position, y-position, width, height, wall-color
            // consider the position to be the top left corner of the rectangle
            // each new line is another wall
            new Walls(160, 300, 200, 50),
        };

        public void Setup()
        {
            AudioManager.Setup();
            AudioManager.Start_Music();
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

            for (int i = 0; i < spikes.Length; i++)
            {
                spikes[i].Update();
            }

            for (int i = 0; i < platforms.Length; i++)
            {
                platforms[i].Update(Time.DeltaTime);
            }

            player.Update(Time.DeltaTime);
        }
        public Array Get_Walls()
        {
            return walls;
        }
        public Array Get_Spikes()
        {
            return spikes;
        }
        public Array Get_Platforms()
        {
            return platforms;
        }
    }

}
