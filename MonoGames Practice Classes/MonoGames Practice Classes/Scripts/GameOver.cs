using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System.Diagnostics;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class GameOver
    {
        private double timeLimit;
        private double totalTime;

        private Audio gameAudio;
        private bool songIsPlaying;
        public GameOver(Audio GA)
        {
            gameAudio = GA;
            songIsPlaying = false;
            totalTime = 0.0f;
            timeLimit = 3.0f;

        }

        public E_Gamestates Update(double deltaTime)
        {
            if (!songIsPlaying)
            {
                gameAudio.PlaySong(2, true);
                songIsPlaying = true;
            }

            totalTime += deltaTime;

            if (totalTime >= timeLimit)
            {
                totalTime = 0;
                MediaPlayer.Stop();
                songIsPlaying = false;
                return E_Gamestates.Menu;
                
            }
            else
            { 
                return E_Gamestates.GameOver;
            }
            

        }

        public void Draw(GraphicsDevice graphics)
        { 
            
            graphics.Clear(Color.White);

        }

    }
}
