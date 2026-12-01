using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class Menu
    {
        Vector2 screenWH;
        Player player;

        private Texture2D ButtonSprite;
        private Audio gameAudio;
        private bool songIsPlaying;

        public Menu(Vector2 dimensions, Audio GA)
        {
            gameAudio = GA;
            songIsPlaying = false;
            screenWH = dimensions; //used to know how large the screen is and will be used to detect if the mouse cursor is within these dimensions
        }

        public void LoadContent(ContentManager cm)
        {
            ButtonSprite = cm.Load<Texture2D>("Button_Dark");
        }

        public E_Gamestates Update(Game1 game)
        {
            if (!songIsPlaying)
            { 
                gameAudio.PlaySong(0,true);
                songIsPlaying = true;
            }

            if (Mouse.GetState().X >= 647 && Mouse.GetState().X <= 962 && Mouse.GetState().Y >= 492 && Mouse.GetState().Y <= 572 && Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                songIsPlaying = false;
                if (MediaPlayer.State == MediaState.Playing)
                {
                    MediaPlayer.Stop();
                }
                return E_Gamestates.Play; //whilst in the menu if the player presses left mouse on the game screen they will be taken into the playing state
            }
            else if (Mouse.GetState().X >= 0 && Mouse.GetState().X <= screenWH.X - 1 && Mouse.GetState().Y >= 0 && Mouse.GetState().Y <= screenWH.Y - 1 && Mouse.GetState().RightButton == ButtonState.Pressed)
            {
                return E_Gamestates.GameOver; //whilst in the menu if the player presses right mouse on the game screen they will be taken into the playing state
            }
            else
            {
                return E_Gamestates.Menu; //if nothing is pressed or if the mouse cursor isnt within the screen dimensions then the player will remain within the menu
            }

        }

        public void Draw(GraphicsDevice graphics, SpriteBatch sprite)
        {
            graphics.Clear(Color.Crimson); //draws background of the menu screen
            sprite.Draw(ButtonSprite, new Rectangle(647, 492, 369, 94), Color.White);
        }
    }
}
