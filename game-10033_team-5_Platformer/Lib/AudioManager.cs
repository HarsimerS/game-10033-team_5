using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    internal static class AudioManager
    {
        static Sound jump_sfx;
        static Sound move_sfx;
        static Sound win_sfx;
        static Sound lose_sfx;
        static Music bg_music;
        public static void Setup()
        {
            // Sound files do not exist yet, but will not error as it will play an empty sound
            // Paths are to be changed once files are added
            jump_sfx = Audio.LoadSound("Assets/Sounds/jump.wav");
            move_sfx = Audio.LoadSound("Assets/Sounds/move.wav");
            win_sfx = Audio.LoadSound("Assets/Sounds/win.wav");
            lose_sfx = Audio.LoadSound("Assets/Sounds/lose.wav");
            bg_music = Audio.LoadMusic("Assets/Sounds/bg_music.mp3");
        }

        public static void Play_Jump()
        {
            Audio.Play(jump_sfx);
        }
        public static void Play_Win()
        {
            Audio.Play(win_sfx);
        }
        public static void Play_Lose()
        {
            Audio.Play(lose_sfx);
        }
        public static void Play_Move()
        {
            if (!Audio.IsPlaying(move_sfx))
            {
                Audio.Play(move_sfx);
            }
        }

        public static void Start_Music()
        {
            Audio.SetVolume(bg_music, 0.5f);
            Audio.Play(bg_music);
        }

        public static void Stop_Music() => Audio.Stop(bg_music);
    }
}