using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class Audio
    {
        private List<SoundEffectInstance> SoundInstance = new List<SoundEffectInstance>();
        private List<Song> Songs;

        public Audio(ContentManager cm)
        {
            LoadContent(cm);

        }

        private void LoadContent(ContentManager cm)
        {
            List<SoundEffect> sfx = new List<SoundEffect>();
            sfx.Add(cm.Load<SoundEffect>("error3"));
            sfx.Add(cm.Load<SoundEffect>("footstep_concrete_003"));
            sfx.Add(cm.Load<SoundEffect>("footstep08"));
            sfx.Add(cm.Load<SoundEffect>("jump1"));

            for (int sfxnum = 0; sfxnum < sfx.Count; sfxnum++)
            {
                SoundInstance.Add(sfx[sfxnum].CreateInstance());
            }

            Songs = new List<Song>();
            //loads song into local variable 
            //Song gamesound = cm.Load<Song>("Farm Frolics");
            //Songs.Add(gamesound);
            //gamesound = cm.Load<Song>("Mission Plausible");
            //Songs.Add(gamesound);
            //gamesound = cm.Load<Song>("Sad Descent");
            //Songs.Add(gamesound);

            List<Song> gameSongs = new List<Song>();
            gameSongs.Add(cm.Load<Song>("Farm Frolics"));
            gameSongs.Add(cm.Load<Song>("Mission Plausible"));
            gameSongs.Add(cm.Load<Song>("Sad Descent"));
            for (int songNum = 0; songNum < gameSongs.Count; songNum++)
            {
                Songs.Add(gameSongs[songNum]);
            }
        }

        public void PlaySFX(float volume, int soundEffect)
        {
            SoundInstance[soundEffect].Volume = volume;
            SoundInstance[soundEffect].Play();
        }

        public void PlaySong(int songTrack, bool loopTrack)
        {
            MediaPlayer.IsRepeating = loopTrack;
            MediaPlayer.Play(Songs[songTrack]);
        }
    }
}
