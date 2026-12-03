using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;
using System;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class Player : Creature
    {
        private int lives;
        private int initialLives;
        private int score;
        public bool invincible;
        public bool CanKnockback;
        private double KnockbackTime;
        private Vector2 KnockbackDirection;

        public Player(Vector2 startPos, int paramLives, Level paramCurrentLevel, Rectangle rect, Audio GA) : base(startPos, paramCurrentLevel, rect, GA) //constructor for the play class to use to create an instance of the player once playing has begun
        {
            initialLives = paramLives;
            lives = paramLives;     //using speed as an input parameter so can change speed from play script (getting comfortable with overriding and adding input parameters into constructors)
            score = 0;
            e_currentAnimation = Animations.Idle;
            invincible = false;
            CanKnockback = false;
            KnockbackTime = 0;

        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            switch (e_currentAnimation)
            {
                case Animations.Idle:
                    if (isFacingRight)
                    {
                        spriteBatch.Draw(Sprite, currentPosition, new Rectangle(FrameIndex * spriteDimensions.Width + spriteDimensions.Width, 0, spriteDimensions.Width, spriteDimensions.Height), Color.White);
                    }
                    else if (!isFacingRight)
                    {
                        spriteBatch.Draw(Sprite, currentPosition, new Rectangle(FrameIndex * spriteDimensions.Width + spriteDimensions.Width, 0, spriteDimensions.Width, spriteDimensions.Height), Color.White, 0f, Vector2.Zero, 1.0f, SpriteEffects.FlipHorizontally, 0f);
                    }
                    break;
                case Animations.Walk:
                    if (isFacingRight)
                    {
                        spriteBatch.Draw(Sprite, currentPosition, new Rectangle(FrameIndex * spriteDimensions.Width + spriteDimensions.Width, 64, spriteDimensions.Width, spriteDimensions.Height), Color.White);
                    }
                    else if (!isFacingRight)
                    {
                        spriteBatch.Draw(Sprite, currentPosition, new Rectangle(FrameIndex * spriteDimensions.Width + spriteDimensions.Width, 64, spriteDimensions.Width, spriteDimensions.Height), Color.White, 0f, Vector2.Zero, 1.0f, SpriteEffects.FlipHorizontally, 0f);
                    }
                    break;
                case Animations.Jump:
                    if (isFacingRight)
                    {
                        spriteBatch.Draw(Sprite, currentPosition, new Rectangle(0, 320, spriteDimensions.Width, spriteDimensions.Height), Color.White);
                    }
                    else if (!isFacingRight)
                    {
                        spriteBatch.Draw(Sprite, currentPosition, new Rectangle(0, 320, spriteDimensions.Width, spriteDimensions.Height), Color.White, 0f, Vector2.Zero, 1.0f, SpriteEffects.FlipHorizontally, 0f);
                    }
                    break;
                case Animations.Fall:
                    if (isFacingRight)
                    {
                        spriteBatch.Draw(Sprite, currentPosition, new Rectangle(64, 320, spriteDimensions.Width, spriteDimensions.Height), Color.White);
                    }
                    else if (!isFacingRight)
                    {
                        spriteBatch.Draw(Sprite, currentPosition, new Rectangle(64, 320, spriteDimensions.Width, spriteDimensions.Height), Color.White, 0f, Vector2.Zero, 1.0f, SpriteEffects.FlipHorizontally, 0f);
                    }
                    break;
                default:
                    break;
            }
        }

        public override void Up(float speed)    //overriding up movement function and changing the speed of the player
        {
            maxFrameIndex = 0;
            base.Up(speed);
        }

        public override void Down(float speed)
        {
            maxFrameIndex = 0;
            if (currentLevel.IsWallOrPlatform((int)currentPosition.X, (int)currentPosition.Y + (spriteDimensions.Height - 1), "DeathBarrier") ||
                currentLevel.IsWallOrPlatform((int)currentPosition.X + (spriteDimensions.Width - 1), (int)currentPosition.Y + (spriteDimensions.Height - 1), "DeathBarrier"))
            {
                LoseLife();
                ResetPosition();
                gameAudio.PlaySFX(0.25f, 0);
                invincible = false;
            }

            base.Down(speed);
        }

        public override void Left(int AudioIndex, float volume)  //overriding left movement function and changing the speed of the player
        {
            maxFrameIndex = 5;
            if (currentLevel.IsWallOrPlatform((int)currentPosition.X, (int)currentPosition.Y, "DeathBarrier") &&
                currentLevel.IsWallOrPlatform((int)currentPosition.X, (int)currentPosition.Y + spriteDimensions.Height - 1, "DeathBarrier"))
            {
                LoseLife();
                ResetPosition();
                gameAudio.PlaySFX(0.25f, 0);
                invincible = false;
            }

            base.Left(AudioIndex, volume);
            isFacingRight = false;
        }

        public override void Right(int AudioIndex, float volume) //overriding right movement function and changing the speed of the player
        {
            maxFrameIndex = 5;
            if (currentLevel.IsWallOrPlatform((int)currentPosition.X + spriteDimensions.Width - 1, (int)currentPosition.Y + spriteDimensions.Height - 1, "DeathBarrier") ||
                currentLevel.IsWallOrPlatform((int)currentPosition.X + spriteDimensions.Width - 1, (int)currentPosition.Y, "DeathBarrier"))
            {
                LoseLife();
                ResetPosition();
                gameAudio.PlaySFX(0.25f, 0);
                invincible = false;
            }
            base.Right(AudioIndex, volume);
            isFacingRight = true;
        }

        public int GetLives()
        {
            return lives;
        }

        public int GetScore()
        { 
            return score;
        }

        public void ResetScore()
        {
            score = 0;
        }


        public void AddScore(int addScore)
        {
            score += addScore;
        }

        public void LoseLife()
        {
            if (!invincible)
            {
                lives--;
                isDead = false;
                invincible = true;
            }
        }

        public void ResetLives()
        {
            lives = initialLives;
        }

        public void SetIdleFrames()
        {
            maxFrameIndex = 3;
        }

        public void SetKnockback(Creature creature, double DeltaTime)
        { 
            //double maxTime = 0.1;
            KnockbackDirection = currentPosition - creature.GetCurrentPosition();
            CanKnockback = true;
            //currentPosition += KnockbackDirection / 8;
            /*for (double currentTime = 0; currentTime <= maxTime; currentTime += DeltaTime)
            {
                Console.WriteLine("current time is " + currentTime + "max Time is" + maxTime + "delta time is " + DeltaTime);
                currentPosition += KnockbackDirection/2;
                currentPosition.Y -= 10;
            }
            invincible = false;*/
            //LoseLife();
        }

        public void KnockbackEvent(double DeltaTime)
        {
            double maxTime = 0.3;
            KnockbackTime += DeltaTime;
            if (KnockbackTime <= maxTime)
            {
                currentPosition.Y -= 12;
                //currentPosition += KnockbackDirection / 10;

                if (KnockbackDirection.X >= 0)
                {
                    if (!currentLevel.IsWallOrPlatform((int)currentPosition.X + spriteDimensions.Width + 8, (int)currentPosition.Y + spriteDimensions.Height - 4, "Both") &&    //checks if the character is not colliding on the bottom right corner with a wall or platform AND
                        !currentLevel.IsWallOrPlatform((int)currentPosition.X + spriteDimensions.Width + 8, (int)currentPosition.Y, "Both"))    //checks if the character is not colliding on the top right corner with a wall or platform
                    {
                        currentPosition.X += 10; //moves character to the right by using speed
                    }
                }
                else if (KnockbackDirection.X <= 0)
                {
                    if (!currentLevel.IsWallOrPlatform((int)currentPosition.X - 8, (int)currentPosition.Y, "Both") &&   //checks if the top left corner of the character is not colliding with a wall or platform AND
                        !currentLevel.IsWallOrPlatform((int)currentPosition.X - 8, (int)currentPosition.Y + spriteDimensions.Height - 4, "Both"))   //checks if the bottom left corner of the character is not colliding with a wall or platform
                    {
                        currentPosition.X -= 10; //move character left by using speed
                    }
                }
            }
            else if (KnockbackTime >= maxTime)
            {
                CanKnockback = false;
                KnockbackTime = 0;
                invincible = false;
            }
        }
    }
}
