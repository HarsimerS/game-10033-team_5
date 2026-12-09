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
            jump_sfx = Audio.LoadSound("Assets/Sounds/Assignment 5 SFX/lighthearted-dev__8-bit-jump.wav");
            move_sfx = Audio.LoadSound("Assets/Sounds/Assignment 5 SFX/original-evretro__8-bit-footsteps_running-1.5x.mp3");
            win_sfx = Audio.LoadSound("Assets/Sounds/Assignment 5 SFX/jhyland_win-sfx.mp3");
            lose_sfx = Audio.LoadSound("Assets/Sounds/Assignment 5 SFX/lesiakower-game-over-sound-effect-331435");
            bg_music = Audio.LoadMusic("Assets/Sounds/Assignment 5 SFX/(IN CASE FOR BACKROUND MUSIC)evretro__8-bit-brisk-music-loop");
        }

        public static void Play_Jump(float vol = 0f)
        {
            Audio.SetVolume(jump_sfx, vol);
            Audio.Play(jump_sfx);
        }
        public static void Play_Win(float vol = 0f)
        {
            Audio.Play(win_sfx);
        }
        public static void Play_Lose(float vol = 0f)
        {
            Audio.Play(lose_sfx);
        }
        public static void Play_Move(float vol = 0f)
        {
            if (!Audio.IsPlaying(move_sfx))
            {
                Audio.Play(move_sfx);
            }
        }

        public static void Start_Music(float vol = 0f)
        {
            Audio.SetVolume(bg_music, vol);
            Audio.Play(bg_music);
        }

        public static void Stop_Music()
        {
            Audio.Stop(bg_music);
        }
    }
}