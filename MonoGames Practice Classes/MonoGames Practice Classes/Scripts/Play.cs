using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class Play
    {
        public Player player; //references the player script

        Level level;
        private Texture2D enemySprite;
        List<Enemy> enemies = new List<Enemy>();
        List<HorizontalEnemy> horizontalEnemies = new List<HorizontalEnemy>();
        List<ChargingEnemy> chargingEnemies = new List<ChargingEnemy>();
        List<Cherry> cherries = new List<Cherry>();
        List<Gem> gems = new List<Gem>();
        private Texture2D cherrySprite;
        private Texture2D gemSprite;

        private bool JumpIsPressed;
        private string LivesText;

        private RenderTarget2D renderTarget;

        private Texture2D background;
        private Texture2D background2;
        private Texture2D foreground;
        private Texture2D foreground2;
        private Vector2 playingPosition;

        private Audio gameAudio;
        private bool songIsPlaying;
        public Play(Audio GA) //constructor that calls forth the enemy and player constructors and puts in their parameters
        {
            gameAudio = GA;
            songIsPlaying = false;

            level = new Level();
            player = new Player(level.GetPlayerSpawn(), 3, level, new Rectangle(0, 0, 64, 64), GA);
            for (int enemyCount = 0; enemyCount < level.basicEnemyCount;)
            {
                enemies.Add(new Enemy(level.basicEnemySpawns[enemyCount], level, new Rectangle(0, 0, 52, 72), GA));
                enemies[enemyCount].NewSpawnPoint(level.basicEnemySpawns[enemyCount]);
                enemyCount++;
            }
            for (int horizontalEnemyCount = 0; horizontalEnemyCount < level.horizontalEnemySpawns.Count; horizontalEnemyCount++)
            { 
                horizontalEnemies.Add(new HorizontalEnemy(level.horizontalEnemySpawns[horizontalEnemyCount], level, new Rectangle(0, 306, 52, 72), GA));
                horizontalEnemies[horizontalEnemyCount].NewSpawnPoint(level.horizontalEnemySpawns[horizontalEnemyCount]);
            }
            for (int chargingEnemyCount = 0; chargingEnemyCount < level.chargingEnemySpawns.Count; chargingEnemyCount++)
            {
                chargingEnemies.Add(new ChargingEnemy(level.chargingEnemySpawns[chargingEnemyCount], level, new Rectangle(0, 306, 52, 72), GA));
                chargingEnemies[chargingEnemyCount].NewSpawnPoint(level.chargingEnemySpawns[chargingEnemyCount]);
            }

            for (int cherryCount = 0; cherryCount < level.cherryCollectibleSpawns.Count; cherryCount++)
            {
                cherries.Add(new Cherry(level.cherryCollectibleSpawns[cherryCount], player, new Rectangle(0, 0, 64, 64)));
            }
            for (int gemCount = 0; gemCount < level.gemCollectibleSpawns.Count; gemCount++)
            {
                gems.Add(new Gem(level.gemCollectibleSpawns[gemCount], player, new Rectangle(0, 0, 74, 64)));
            }

            JumpIsPressed = false;
        }

        public void LoadContent(ContentManager cm, GraphicsDeviceManager graphicsManager, GraphicsDevice graphics)
        {
            renderTarget = new RenderTarget2D(graphics, (int)level.GetLevelSize().X, (int)level.GetLevelSize().Y);
            player.LoadContent(cm, "MainCharacterFox"); //loads the sprite sheet of CharacterSprites onto the 2D texture asset

            foreach (Enemy enemy in enemies)
            {
                enemy.LoadContent(cm, "OrcEnemySprites"); //loads the sprite sheet of the OrcEnemySprites onto the 2D texture asset
                enemySprite = enemy.Sprite;
            }
            foreach (HorizontalEnemy horizontalEnemy in horizontalEnemies)
            {
                horizontalEnemy.LoadContent(cm, "OrcEnemySprites");
            }
            foreach (ChargingEnemy chargingEnemy in chargingEnemies)
            {
                chargingEnemy.LoadContent(cm, "OrcEnemySprites");
            }

            level.LoadContent(cm, "StoneWallTexture", "platform-wood", "Win Screen"); //loads the sprite sheet of the StoneWallTexture onto the 2D texture asset

            foreach (Cherry cherry in cherries)
            {
                cherry.LoadContent(cm, "BigCherry");
                cherrySprite = cherry.CollectibleSprite;
            }
            foreach (Gem gem in gems)
            {
                gem.LoadContent(cm, "BigGem");
                gemSprite = gem.CollectibleSprite;
            }
            background = cm.Load<Texture2D>("BackgroundSunnyLand");
            background2 = cm.Load<Texture2D>("middle");
            foreground = cm.Load<Texture2D>("Tree");
            foreground2 = cm.Load<Texture2D>("rock-2");
        }

        public E_Gamestates Update(double DeltaTime, GraphicsDevice graphics, GraphicsDeviceManager graphicsManager)
        {
            LivesText = "Lives: " + player.GetLives();

            if (!songIsPlaying)
            {
                gameAudio.PlaySong(1, true);
                songIsPlaying = true;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                return E_Gamestates.Menu; //takes players back to the menu if they press the escape button
            }

            if (player.NextLevel() == true && level.GetCurrentLevel() < 3) //if the player presses Enter then the game will reset the player and enemy positions, reset the players lives and reset the level
            {
                level.NextLevel();
                resetPlayingLevel(graphics);
                return E_Gamestates.Play;
            }

            if (player.NextLevel() == true && level.GetCurrentLevel() >= 2) //if the player presses P then the game will reset the player and enemy positions, reset the players lives and reset the level
            {
                level.ResetLevels();
                resetPlayingLevel(graphics);
                return E_Gamestates.GameOver;
            }

            if (player.CanKnockback == true)
            {
                player.KnockbackEvent(DeltaTime);
            }

            foreach (Enemy enemy in enemies)
            {
                if (enemy.CollidesWith(player) == true || player.CollidesWith(enemy) == true && player.invincible == false) //if the player gets caught and they have no lives remaining then the player gets taken to the gameover screen
                {
                    player.LoseLife();
                    gameAudio.PlaySFX(0.25f, 0);
                    player.SetKnockback(enemy, DeltaTime);
                    //resetPlayingLevel(graphics);
                    if (player.GetLives() <= 0)
                    {
                        resetPlayingLevel(graphics);
                        player.ResetLives();
                        level.ResetLevels();
                        return E_Gamestates.GameOver;
                    }
                    else
                    {
                        return E_Gamestates.Play;
                    }
                }
            }
            //if the player hasn't been caught or pressed escape this code will run and the player will be able to move around the level and the enemies will chase the player
            foreach (HorizontalEnemy horizontalEnemy in horizontalEnemies)
            {
                if (horizontalEnemy.CollidesWith(player) == true || player.CollidesWith(horizontalEnemy) == true) //if the player gets caught and they have no lives remaining then the player gets taken to the gameover screen
                {
                    player.LoseLife();
                    gameAudio.PlaySFX(0.25f, 0);
                    player.SetKnockback(horizontalEnemy, DeltaTime);
                    //resetPlayingLevel(graphics);
                    if (player.GetLives() <= 0)
                    {
                        resetPlayingLevel(graphics);
                        player.ResetLives();
                        level.ResetLevels();
                        return E_Gamestates.GameOver;
                    }
                    else
                    {
                        return E_Gamestates.Play;
                    }
                }
            }

            foreach (ChargingEnemy chargingEnemy in chargingEnemies)
            {
                if (chargingEnemy.CollidesWith(player) == true || player.CollidesWith(chargingEnemy) == true)
                {
                    player.LoseLife();
                    gameAudio.PlaySFX(0.25f, 0);
                    player.SetKnockback(chargingEnemy, DeltaTime);
                    //resetPlayingLevel(graphics);
                    if (player.GetLives() <= 0)
                    {
                        resetPlayingLevel(graphics);
                        player.ResetLives();
                        level.ResetLevels();
                        return E_Gamestates.GameOver;
                    }
                    else
                    {
                        return E_Gamestates.Play;
                    }
                }
            }

            if (player.isDead) //checks to see if the player has died
            { 
                resetPlayingLevel(graphics);
                player.LoseLife();
                if (player.GetLives() <= 0)
                {
                    player.ResetLives();
                    level.ResetLevels();
                    resetPlayingLevel(graphics);
                    return E_Gamestates.GameOver;
                }
                else
                {
                    return E_Gamestates.Play;
                }
            }

            //Console.WriteLine(chargingEnemy.chargingTime.ToString());
            foreach (ChargingEnemy chargingEnemy in chargingEnemies)
            {
                chargingEnemy.OnSameRow(player);
                chargingEnemy.Charge(player, DeltaTime);
                chargingEnemy.Run();
                chargingEnemy.UpdateAnimation(DeltaTime);
            }

            foreach (HorizontalEnemy horizontalEnemy in horizontalEnemies)
            {
                horizontalEnemy.JumpOrFall();
                horizontalEnemy.Chase(player);
                horizontalEnemy.UpdateAnimation(DeltaTime);
            }
            //horizonEnemy.JumpOrFall();
            player.JumpOrFall();
            PlayerMovement(DeltaTime, graphicsManager); //calls movement function
            foreach (Enemy enemy in enemies)
            {
                enemy.Chase(player);    //calls enemy chase function and inputs new instance of the player so the enemy character knows who to chases
                enemy.UpdateAnimation(DeltaTime); //updates the animation of the enemy based on the current state
            }
            //horizonEnemy.Chase(player);
            //horizonEnemy.UpdateAnimation(DeltaTime);
            foreach (Cherry cherry in cherries)
            {
                cherry.UpdateAnimation(DeltaTime);
                cherry.CollidesWith(player);
            }
            foreach (Gem gem in gems)
            { 
                gem.UpdateAnimation(DeltaTime);
                gem.CollidesWith(player);
            }
            //Console.WriteLine("Player Lives: " + player.GetLives());
            return E_Gamestates.Play;   //user continues in play state until conditions chase



        }

        private void resetPlayingLevel(GraphicsDevice graphics)
        {
            songIsPlaying = false;
            if (MediaPlayer.State == MediaState.Playing)
            { 
                MediaPlayer.Stop();
            }

            renderTarget = new RenderTarget2D(graphics, (int)level.GetLevelSize().X, (int)level.GetLevelSize().Y);
            player.NewSpawnPoint(level.GetPlayerSpawn());

            player.ResetPosition();
            horizontalEnemies.Clear();
            enemies.Clear();
            chargingEnemies.Clear();
            gems.Clear();
            cherries.Clear();

            for (int enemyCount = 0; enemyCount < level.basicEnemyCount;)
            {
                if (level.basicEnemyCount > (enemies.Count))
                {
                    enemies.Add(new Enemy(level.basicEnemySpawns[enemyCount], level, new Rectangle(0, 0, 52, 72), gameAudio));

                }
                enemies[enemyCount].NewSpawnPoint(level.basicEnemySpawns[enemyCount]);
                enemyCount++;
            }
            foreach (Enemy enemy in enemies)
            {
                enemy.Sprite = enemySprite;
                enemy.ResetPosition();
            }

            for (int horizontalCount = 0; horizontalCount < level.horizontalEnemySpawns.Count; horizontalCount++)
            { 
                horizontalEnemies.Add(new HorizontalEnemy(level.horizontalEnemySpawns[horizontalCount], level, new Rectangle(0, 306, 52, 72), gameAudio));
                horizontalEnemies[horizontalCount].Sprite = enemySprite;
                horizontalEnemies[horizontalCount].NewSpawnPoint(level.horizontalEnemySpawns[horizontalCount]);
                horizontalEnemies[horizontalCount].ResetPosition();
            }
            for (int chargingCount = 0; chargingCount < level.chargingEnemySpawns.Count; chargingCount++)
            { 
                chargingEnemies.Add(new ChargingEnemy(level.chargingEnemySpawns[chargingCount], level, new Rectangle(0, 306, 52 ,72), gameAudio));
                chargingEnemies[chargingCount].Sprite = enemySprite;
                chargingEnemies[chargingCount].NewSpawnPoint(level.chargingEnemySpawns[chargingCount]);
                chargingEnemies[chargingCount].ResetPosition();
            }

            for (int cherryCount = 0; cherryCount < level.cherryCollectibleSpawns.Count; cherryCount++)
            {
                cherries.Add(new Cherry(level.cherryCollectibleSpawns[cherryCount], player, new Rectangle(0, 0, 64, 64)));
                cherries[cherryCount].CollectibleSprite = cherrySprite;
            }
            for (int gemCount = 0; gemCount < level.gemCollectibleSpawns.Count; gemCount++)
            {
                gems.Add(new Gem(level.gemCollectibleSpawns[gemCount], player, new Rectangle(0, 0, 74, 64)));
                gems[gemCount].CollectibleSprite = gemSprite;
            }
        }


        public void Draw(GraphicsDevice graphics, SpriteBatch sprite, HUD gameHUD, GraphicsDeviceManager graphicsManager)
        {
            DrawRenderTarget(sprite, graphics, graphicsManager);
            graphics.Clear(Color.CornflowerBlue);   //sets background of the playing state
            sprite.Begin();

            int rectx = (int)player.GetCurrentPosition().X - graphicsManager.PreferredBackBufferWidth / 2;
            int recty = (int)player.GetCurrentPosition().Y - graphicsManager.PreferredBackBufferHeight / 2;

            if (rectx > (int)GetLevelWH().X - graphicsManager.PreferredBackBufferWidth)
            {
                rectx = (int)GetLevelWH().X - graphicsManager.PreferredBackBufferWidth;
            }
            else if (rectx < 0)
                rectx = 0;

            if (recty > (int)GetLevelWH().Y - graphicsManager.PreferredBackBufferHeight)
            {
                recty = (int)GetLevelWH().Y - graphicsManager.PreferredBackBufferHeight;
            }
            else if (recty < 0)
                recty = 0;

            sprite.Draw(renderTarget, new Vector2(0, 0), new Rectangle(rectx, recty, graphicsManager.PreferredBackBufferWidth, graphicsManager.PreferredBackBufferHeight), Color.White);

            gameHUD.SetMessage("Level: " + level.GetCurrentLevel());
            gameHUD.DrawString(sprite, new Vector2(graphicsManager.PreferredBackBufferWidth - 200, 10), Color.Black);
            gameHUD.DrawLives(sprite, new Vector2(20, 20), player.GetLives());
            gameHUD.SetMessage("Score: " + player.GetScore());
            gameHUD.DrawString(sprite, new Vector2(graphicsManager.PreferredBackBufferWidth / 2, 20), Color.Black);
            sprite.End();
        }

        public Vector2 GetLevelWH()
        {
            return level.GetLevelSize(); //returns the level size to the scene manager so it can be used to set the game window size
        }

        private void PlayerMovement(double deltaTime, GraphicsDeviceManager graphicsManager)    //player movement function that takes in an input of speed
        {
            if (Keyboard.GetState().IsKeyDown(Keys.D))
            {
                player.Right(2, 0.35f);

                if (player.GetCanScroll())
                {
                    if (player.GetCurrentPosition().X < (int)GetLevelWH().X - graphicsManager.PreferredBackBufferWidth / 2 &&
                        player.GetCurrentPosition().X > graphicsManager.PreferredBackBufferWidth/2)
                    {
                        playingPosition.X -= player.GetSpeed();
                    }
                }

                if (player.GetIsJumping() == true)
                {
                    player.SetAnimation(Creature.Animations.Jump);
                }
                else if (player.GetIsFalling() == true)
                {
                    player.SetAnimation(Creature.Animations.Fall);
                }
                else
                {
                    player.SetAnimation(Creature.Animations.Walk);
                }
            }

            if (Keyboard.GetState().IsKeyDown(Keys.A))
            {
                player.Left(2, 0.35f);

                if (player.GetCanScroll())
                {
                    if (player.GetCurrentPosition().X < (int)GetLevelWH().X - graphicsManager.PreferredBackBufferWidth / 2 &&
                        player.GetCurrentPosition().X > graphicsManager.PreferredBackBufferWidth / 2)
                    {
                        playingPosition.X += player.GetSpeed();
                    }
                }

                if (player.GetIsJumping() == true)
                {
                    player.SetAnimation(Creature.Animations.Jump);
                }
                else if (player.GetIsFalling() == true)
                {
                    player.SetAnimation(Creature.Animations.Fall);
                }
                else if (player.GetIsFalling() == false && player.GetIsJumping() == false)
                {
                    player.SetAnimation(Creature.Animations.Walk);
                }
            }


            if (Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                if (!JumpIsPressed)
                {
                    JumpIsPressed = true;
                    player.SetIsJumping();
                    player.SetAnimation(Creature.Animations.Jump);
                }
                //player.Up(speed);
            }

            if (Keyboard.GetState().IsKeyUp(Keys.Space))
            {
                JumpIsPressed = false;
            }

            if (Keyboard.GetState().IsKeyUp(Keys.D) && Keyboard.GetState().IsKeyUp(Keys.A) && Keyboard.GetState().IsKeyUp(Keys.Space))
            {
                if (player.GetIsJumping() == true)
                {
                    player.SetAnimation(Creature.Animations.Jump);
                }
                else if (player.GetIsFalling() == true)
                {
                    player.SetAnimation(Creature.Animations.Fall);
                }
                else
                {
                    player.SetIdleFrames();
                    player.SetAnimation(Creature.Animations.Idle);
                }
            }

            player.UpdateAnimation(deltaTime); //updates the animation of the player based on the current state

        }

        private void DrawRenderTarget(SpriteBatch sprite, GraphicsDevice graphicsDevice, GraphicsDeviceManager graphicsManager)
        {
            graphicsDevice.SetRenderTarget(renderTarget);
            graphicsDevice.Clear(Color.CornflowerBlue);
            sprite.Begin();
            for (int Back1 = 0; Back1 < 5; Back1++)
            {
                sprite.Draw(background, new Vector2((background.Width * Back1) + playingPosition.X * 0.1f - 200, 0), new Rectangle(0, 0, background.Width, background.Height), Color.White);
            }
            for (int Back2 = 0; Back2 < 35; Back2++)
            {
                sprite.Draw(background2, new Vector2((background2.Width * Back2) + playingPosition.X * 0.25f - 300, GetLevelWH().Y - 380), new Rectangle(0, 0, background2.Width, background2.Height), Color.White);
                sprite.Draw(background2, new Vector2((background2.Width * Back2) + playingPosition.X * 0.25f - 364, GetLevelWH().Y - 330), new Rectangle(0, 0, background2.Width, background2.Height), Color.White);
            }
            level.Draw(sprite);
            player.Draw(sprite);  //creates a rectangle on the spritesheet that will be placed on given coordinates and outputs whatever sprite is there. 0,0 is the top left corner of the sprite sheet
            foreach (Enemy enemy in enemies)
            {
                enemy.Draw(sprite);
            }
            foreach (HorizontalEnemy horizontalEnemy in horizontalEnemies)
            { 
                horizontalEnemy.Draw(sprite);
            }
            foreach (ChargingEnemy chargingEnemy in chargingEnemies)
            {
                chargingEnemy.Draw(sprite);
            }

            //horizonEnemy.Draw(sprite);

            foreach (Cherry cherry in cherries)
            {
                cherry.Draw(sprite);
            }

            foreach (Gem gem in gems)
            { 
                gem.Draw(sprite);
            }

            if (level.GetCurrentLevel() == 1)
            {
                for (int Front1 = 0; Front1 < 6; Front1++)
                {
                    sprite.Draw(foreground, new Vector2((foreground.Width * Front1 * 4) - playingPosition.X * 0.35f, 978), new Rectangle(0, 0, foreground.Width, foreground.Height), Color.White);
                }
            }
            sprite.End();
            graphicsDevice.SetRenderTarget(null);
        }
    }
}
