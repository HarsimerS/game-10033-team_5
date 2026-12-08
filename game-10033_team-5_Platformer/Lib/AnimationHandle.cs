using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;

namespace MohawkGame2D
{
    internal class Animation
    {
        Texture2D sheet;
        int frame_count; // how many frames are in the sheet
        Vector2 frame_size; // size of one frame in pixels
        float frame_time; // seconds each frame stays on screen

        int current_frame = 0;
        float timer = 0;

        public Animation(string path, int frames, float frame_width, float frame_height, float fps)
        {
            sheet = Graphics.LoadTexture(path);
            frame_count = frames;
            frame_size = new Vector2(frame_width, frame_height);
            frame_time = 1f / fps;
        }

        public void Update(float deltaTime)
        {
            timer += deltaTime;
            if (timer >= frame_time)
            {
                timer -= frame_time;
                current_frame++;

                // Goes from the last frame to the first frame
                if (current_frame >= frame_count)
                {
                    current_frame = 0;
                }
            }
        }

        public void Draw(Vector2 position)
        {
            Vector2 frame_pos = new Vector2(current_frame * frame_size.X, 0);
            Graphics.DrawSubset(sheet, position, frame_pos, frame_size);
        }

        // Start from frame 0 (use when switching animations)
        public void Reset()
        {
            current_frame = 0;
            timer = 0;
        }
    }
}