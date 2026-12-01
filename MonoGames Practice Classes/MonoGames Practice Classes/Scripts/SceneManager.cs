using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;
using System.Diagnostics;

namespace MonoGames_Practice_Classes.Scripts
{
    public enum E_Gamestates
    {
        Menu = 0,
        Play = 1,
        GameOver = 2
    }


    internal class SceneManager
    {
        E_Gamestates e_scene;
        Menu menu;
        Play playing;
        GameOver gameEnd;

        //protected SpriteFont gameFont;
        //private string gameText;
        private HUD gameHUD;

        private Audio gameAudio;
        private ContentManager cm;
        Player player;

        public SceneManager(ContentManager contentManager)
        {
            cm = contentManager;
            gameAudio = new Audio(cm);

            e_scene = E_Gamestates.Menu;
            playing = new Play(gameAudio);
            gameEnd = new GameOver(gameAudio);
            gameHUD = new HUD();
            menu = new Menu(new Vector2(playing.GetLevelWH().X, playing.GetLevelWH().Y), gameAudio);
        }

        public void Update(Game1 game, GameTime time, GraphicsDevice graphicsDevice, GraphicsDeviceManager graphicsManager)
        {
            double deltaTime = time.ElapsedGameTime.TotalSeconds;

            switch (e_scene)
            {
                case E_Gamestates.Menu:
                    SwitchState(menu.Update(game));
                    gameHUD.SetMessage("Start Game");
                    break;
                case E_Gamestates.Play:
                    SwitchState(playing.Update(deltaTime, graphicsDevice, graphicsManager));
                    player = playing.player;
                    break;
                case E_Gamestates.GameOver:
                    SwitchState(gameEnd.Update(deltaTime));
                    gameHUD.SetMessage("Game Over");
                    break;
                default: break;
            }

        }

        //graphics is used to clear colour
        public virtual void Draw(GraphicsDeviceManager graphicsManager, SpriteBatch sprite, GraphicsDevice graphics)
        {
            switch (e_scene)
            {

                case E_Gamestates.Menu:
                    sprite.Begin();
                    menu.Draw(graphics, sprite);
                    gameHUD.DrawString(sprite, new Vector2(graphicsManager.PreferredBackBufferWidth / 2 - 120, graphicsManager.PreferredBackBufferHeight / 2), Color.White);
                    gameHUD.SetMessage("Foxy's Great Adventure");
                    gameHUD.DrawString(sprite, new Vector2(graphicsManager.PreferredBackBufferWidth / 2 - 250, graphicsManager.PreferredBackBufferHeight / 4), Color.White);
                    //sprite.DrawString(gameFont, gameText, new Vector2(playing.GetScreenWH().X / 2 - 500, playing.GetScreenWH().Y / 2), Color.White);
                    sprite.End();
                    break;
                case E_Gamestates.Play:
                    //sprite.Begin();
                    playing.Draw(graphics, sprite, gameHUD, graphicsManager);
                    //sprite.DrawString(gameFont, gameText, new Vector2(playing.GetScreenWH().X / 2 - 400, 40), Color.White);
                    //sprite.End();
                    break;
                case E_Gamestates.GameOver:
                    sprite.Begin();
                    gameEnd.Draw(graphics);
                    gameHUD.DrawString(sprite, new Vector2(graphicsManager.PreferredBackBufferWidth / 2 - 120, graphicsManager.PreferredBackBufferHeight / 4), Color.Black);
                    gameHUD.SetMessage("Score: " + player.GetScore());
                    gameHUD.DrawString(sprite, new Vector2(graphicsManager.PreferredBackBufferWidth / 2 - 120, graphicsManager.PreferredBackBufferHeight / 2), Color.Black);
                    //sprite.DrawString(gameFont, gameText, new Vector2(playing.GetScreenWH().X / 2 - 500, playing.GetScreenWH().Y / 2), Color.Black);
                    sprite.End();
                    break;
                default: break;

            }

        }

        //method for reading current state
        private void SwitchState(E_Gamestates state)
        {
            e_scene = state;
        }


        public void LoadContent(GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice)
        {
            menu.LoadContent(cm);
            playing.LoadContent(cm, graphics, graphicsDevice);
            gameHUD.LoadContent(cm);
            //graphics.PreferredBackBufferWidth = (int)playing.GetLevelWH().X;
            //graphics.PreferredBackBufferHeight = (int)playing.GetLevelWH().Y;
            graphics.ApplyChanges();
            //menu = new Menu(new Vector2(playing.GetLevelWH().X, playing.GetLevelWH().Y), gameAudio);
        }

    }
}
