// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    public class Game // Game is treated as the "Level Builder"
    {
        // Spawn position of the player once game starts
        Player player = new Player(new Vector2(40, 300));

        Platform[] platforms =
        {
            // start-pos, end-pos, speed, size
            new Platform(new Vector2(425, 175), new Vector2(340, 175), 40f, new Vector2(50, 10)),
            new Platform(new Vector2(160, 175), new Vector2(245, 175), 40f, new Vector2(50, 10)),
        };
        Spike[] spikes =
        {
            // point1, point2, point3, color
            // each new line is another spike
            new Spike(new Vector2(130, 350), new Vector2(160, 350), new Vector2(145, 325)),
            new Spike(new Vector2(160, 350), new Vector2(190, 350), new Vector2(175, 325)),
            new Spike(new Vector2(190, 350), new Vector2(220, 350), new Vector2(205, 325)),
            new Spike(new Vector2(250, 350), new Vector2(280, 350), new Vector2(265, 325)),
            new Spike(new Vector2(280, 350), new Vector2(310, 350), new Vector2(295, 325)),
            new Spike(new Vector2(310, 350), new Vector2(340, 350), new Vector2(325, 325)),
            new Spike(new Vector2(370, 350), new Vector2(400, 350), new Vector2(385, 325)),
            new Spike(new Vector2(400, 350), new Vector2(430, 350), new Vector2(415, 325)),
            new Spike(new Vector2(430, 350), new Vector2(460, 350), new Vector2(445, 325)),
            new Spike(new Vector2(490, 350), new Vector2(520, 350), new Vector2(505, 325)),
            new Spike(new Vector2(520, 350), new Vector2(550, 350), new Vector2(535, 325)),

            new Spike(new Vector2(130, 240), new Vector2(160, 240), new Vector2(145, 215)),
            new Spike(new Vector2(160, 240), new Vector2(190, 240), new Vector2(175, 215)),
            new Spike(new Vector2(190, 240), new Vector2(220, 240), new Vector2(205, 215)),
            new Spike(new Vector2(220, 240), new Vector2(250, 240), new Vector2(235, 215)),
            new Spike(new Vector2(250, 240), new Vector2(280, 240), new Vector2(265, 215)),
            new Spike(new Vector2(280, 240), new Vector2(310, 240), new Vector2(295, 215)),
            new Spike(new Vector2(310, 240), new Vector2(340, 240), new Vector2(325, 215)),
            new Spike(new Vector2(340, 240), new Vector2(370, 240), new Vector2(355, 215)),
            new Spike(new Vector2(370, 240), new Vector2(400, 240), new Vector2(385, 215)),
            new Spike(new Vector2(400, 240), new Vector2(430, 240), new Vector2(415, 215)),
            new Spike(new Vector2(430, 240), new Vector2(460, 240), new Vector2(445, 215)),
            new Spike(new Vector2(460, 240), new Vector2(490, 240), new Vector2(475, 215)),
        };
        Walls[] walls =
        {
            // x-position, y-position, width, height, wall-color
            // consider the position to be the top left corner of the rectangle
            // each new line is another wall
            new Walls(-10, 0, 10, 360),
            new Walls(640, 0, 10, 360),
            new Walls(0, -10, 640, 10),
            new Walls(0, 350, 640, 10),
            new Walls(100, 310, 30, 40),
            new Walls(220, 310, 30, 40),
            new Walls(340, 310, 30, 40),
            new Walls(460, 310, 30, 40),
            new Walls(550, 290, 100, 100),
            new Walls(600, 250, 100, 100),
            new Walls(490, 210, 30, 30),
            new Walls(0, 240, 550, 10),
            new Walls(0, 200, 50, 10),
            new Walls(50, 160, 50, 10),
            new Walls(0, 120, 50, 10),
            new Walls(50, 80, 150, 10),
            new Walls(300, 80, 65, 10),
            new Walls(465, 80, 175, 10),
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
