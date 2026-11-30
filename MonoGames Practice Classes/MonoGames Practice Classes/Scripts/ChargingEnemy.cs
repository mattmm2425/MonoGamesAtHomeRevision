using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using static MonoGames_Practice_Classes.Scripts.Creature;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class ChargingEnemy : Enemy
    {
        public double chargingTime;
        private double maxChargingTime;
        private bool Walking;
        private bool CanCharge;

        public ChargingEnemy(Vector2 startPos, Level paramCurrentLevel, Rectangle rect, Audio GA) : base(startPos, paramCurrentLevel, rect, GA)
        {
            spriteSheet = new Vector2(302, 216);
            maxFrameIndex = 2;
            SetAnimation(Animations.Idle);
            chargingTime = 0;
            maxChargingTime = 0.8;
            Walking = false;
            Speed = 3.5f;
        }

        public override void Chase(Player player)
        {
            if (currentPosition.Y - 10 == player.GetCurrentPosition().Y)
            { 
            
            }
        }

        public bool SetCharge(Player player)
        {
            if (currentPosition.Y + 10 > player.GetCurrentPosition().Y)
            {
                return CanCharge = true;
            }
            else
            { 
                return CanCharge = false;
            }

        }

        public bool OnSameRow(Creature creature) //checks if the character collides with another creature
        {
            if (currentPosition.Y <= creature.GetCurrentPosition().Y + creature.spriteDimensions.Height + 10 &&
               currentPosition.Y + spriteDimensions.Height + 10 >= creature.GetCurrentPosition().Y)
            {
                if (currentPosition.X <= creature.GetCurrentPosition().X + creature.spriteDimensions.Width + 10)
                {
                    isFacingRight = true;
                }
                else
                {
                    isFacingRight = false;
                }
                return CanCharge = true;
            }
            else
            {
                return CanCharge = false;
            }
        }

        public void Charge(Player player, double deltaTime)
        {
            chargingTime = chargingTime + deltaTime;
            //Console.WriteLine("CHARGING");
            //Console.WriteLine(CanCharge);
            chargingTime = chargingTime + deltaTime;
            if (chargingTime >= maxChargingTime && CanCharge == true)
            {
                Walking = true;
                SetAnimation(Animations.Walk);
            }
            
        }


        public void Run()
        {
            if (Walking == true)
            {
                if (isFacingRight == true)
                {
                    Right(1, 1f);
                }
                else if (!isFacingRight)
                {
                    Left(1, 1f);
                }
            }
            else if (Walking == false && currentPosition.X > startPosition.X)
            {
                Left(1, 1f);
            }
            else if (Walking == false && currentPosition.X < startPosition.X)
            {
                Right(1, 1f);
            }
        }

        public override void Right(int AudioIndex, float volume)
        {
            if (!currentLevel.IsWallOrPlatform((int)currentPosition.X + spriteDimensions.Width - 1, (int)currentPosition.Y + spriteDimensions.Height, "Both") ||
                currentLevel.IsWallOrPlatform((int)currentPosition.X + spriteDimensions.Width - 1, (int)currentPosition.Y + spriteDimensions.Height / 2, "Wall"))
            {
                isFacingRight = false;
                Walking = false;
            }
            else
            {
                currentPosition.X += Speed;
                if (!isJumping)
                {
                    gameAudio.PlaySFX(volume, AudioIndex);
                }
            }

        }

        public override void Left(int AudioIndex, float volume) //moves character left by 1 unit on the X axis
        {
            if (!currentLevel.IsWallOrPlatform((int)currentPosition.X, (int)currentPosition.Y + spriteDimensions.Height, "Both") ||
                currentLevel.IsWallOrPlatform((int)currentPosition.X, (int)currentPosition.Y + spriteDimensions.Height / 2, "Wall"))
            {
                isFacingRight = true;
                Walking = false;
            }
            else
            {
                currentPosition.X -= Speed;
                if (!isJumping)
                {
                    gameAudio.PlaySFX(volume, AudioIndex);
                }
            }
        }

        public override void UpdateAnimation(Double deltaTime) //Updates animations by using the sprite sheet to make the sprite animated.
        {
            if (Walking == true)
            { 
                base.UpdateAnimation(deltaTime);
            }
        }
    }
}
