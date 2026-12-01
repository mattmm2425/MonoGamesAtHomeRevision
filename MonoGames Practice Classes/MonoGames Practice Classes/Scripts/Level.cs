using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;
using System;
using System.IO;
using System.Collections.Generic;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class Level
    {
        private Texture2D wallTexture;
        private Vector2 textureWH = new Vector2(128, 128);
        private string[] levelContent;
        private int currentLevel;
        private Vector2 PlayerStart;
        private Texture2D platformTexture;
        private Texture2D levelEndTexture;
        public int basicEnemyCount = 0;
        public List<Vector2> basicEnemySpawns = new List<Vector2>();
        public List<Vector2> cherryCollectibleSpawns = new List<Vector2>();
        public List<Vector2> gemCollectibleSpawns = new List<Vector2>();
        public List<Vector2> horizontalEnemySpawns = new List<Vector2>();
        public List<Vector2> chargingEnemySpawns = new List<Vector2>();
        public Level()
        {
            currentLevel = 1;
            BuildNewLevel();

        }

        public void LoadContent(ContentManager cm, string wallFilename, string platformFilename, string levelEndFilename)
        {
            wallTexture = cm.Load<Texture2D>(wallFilename);
            platformTexture = cm.Load<Texture2D>(platformFilename);
            levelEndTexture = cm.Load<Texture2D>(levelEndFilename);
            textureWH = new Vector2(wallTexture.Width, wallTexture.Height);
            BuildNewLevel();
        }

        private int GetArrayWidth()
        {
            return levelContent[0].Length;
        }

        private int GetArrayHeight()
        {
            return levelContent.Length;
        }

        public Vector2 GetLevelSize()
        { 
            return new Vector2(GetArrayWidth() * textureWH.X, GetArrayHeight() * textureWH.Y);
        }

        public int GetCurrentLevel()
        {
            return currentLevel;
        }
        public void NextLevel()
        {
            currentLevel ++;
            basicEnemyCount = 0;
            basicEnemySpawns.Clear();
            horizontalEnemySpawns.Clear();
            chargingEnemySpawns.Clear();
            cherryCollectibleSpawns.Clear();
            gemCollectibleSpawns.Clear();
            BuildNewLevel();
        }

        
        private void BuildNewLevel()
        { 
            levelContent = File.ReadAllLines(@"..\Levels\Level " + currentLevel + ".txt");
            foreach (var line in levelContent)
            { 
                Console.WriteLine(line);
            }
            for (int column = 0; column < GetArrayHeight(); column++)
            {
                for (int row = 0; row < GetArrayWidth(); row++)
                {
                    if (levelContent[column][row] == 'P')
                    {
                        PlayerPosition(column, row);
                    }

                    if (levelContent[column][row] == 'E')
                    {
                        basicEnemyCount++;
                        basicEnemySpawns.Add(EnemySpawnPosition(column, row));
                    }

                    if (levelContent[column][row] == 'c')
                    {
                        cherryCollectibleSpawns.Add(CollectibleSpawnPosition(column, row));
                    }

                    if (levelContent[column][row] == 'g')
                    {
                        gemCollectibleSpawns.Add(CollectibleSpawnPosition(column, row));
                    }

                    if (levelContent[column][row] == 'h')
                    {
                        horizontalEnemySpawns.Add(EnemySpawnPosition(column, row));
                    }

                    if (levelContent[column][row] == '!')
                    { 
                        chargingEnemySpawns.Add(EnemySpawnPosition(column, row) + new Vector2(12,56));
                    }
                }
            }
        }
        
        public void ResetLevels()
        { 
            currentLevel = 1;
            basicEnemyCount = 0;
            basicEnemySpawns.Clear();
            horizontalEnemySpawns.Clear();
            chargingEnemySpawns.Clear();
            cherryCollectibleSpawns.Clear();
            gemCollectibleSpawns.Clear();
            BuildNewLevel();
        }
        
        public void Draw(SpriteBatch spriteBatch)
        { 
            for (int column = 0; column < GetArrayHeight(); column++)
            {
                for (int row = 0; row < GetArrayWidth(); row++)
                {
                    if (levelContent[column][row] == 'W')
                    {
                        spriteBatch.Draw(wallTexture, new Vector2(row * textureWH.X, column * textureWH.Y), Color.White);
                    }

                    if (levelContent[column][row] == 'p')
                    { 
                        spriteBatch.Draw(platformTexture, new Vector2(row * textureWH.X, column * textureWH.Y /*- (platformTexture.Height / 2)*/), Color.White);
                    }
                    
                    if (levelContent[column][row] == 'P')
                    {
                        PlayerPosition(column, row);
                    }

                    if (levelContent[column][row] == 'V')
                    { 
                        spriteBatch.Draw(levelEndTexture, new Vector2(row * textureWH.X, column * textureWH.Y), Color.White);
                    }
                    
                    if (levelContent[column][row] == '.')
                    {
                        // empty space, do nothing
                    }

                }
            }
        }

        public bool IsWallOrPlatform(int X, int Y, string type)
        {
            if (type  == "DeathBarrier" && levelContent[(int)(Y / textureWH.Y)][(int)(X / textureWH.X)] == '/') //checks to see if the player is hitting a death barrier
            { 
                return true;
            }

            if (type == "WinBarrier" && levelContent[(int)(Y / textureWH.Y)][(int)(X / textureWH.X)] == 'V')
            {
                return true;
            }

            if (type == "Wall" && levelContent[(int)(Y / textureWH.Y)][(int)(X / textureWH.X)] == 'W')
            {
                return true;
            }
            else if (type == "Platform" && levelContent[(int)(Y / textureWH.Y)][(int)(X / textureWH.X)] == 'p')
            {
                return true;
            }
            else if (type == "Both" && (levelContent[(int)(Y / textureWH.Y)][(int)(X / textureWH.X)] == 'W' || levelContent[(int)(Y / textureWH.Y)][(int)(X / textureWH.X)] == 'p'))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /*  old movement bool used to check if the player can move from a top right persepective
        public bool IsWall(int X, int Y)
        {
            if (levelContent[(int)(Y / textureWH.Y)][(int)(X / textureWH.X)] == 'W')
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
        */
        public bool IsInSameRow(int Y1, int Y2)
        { 
            int first = Y1 / (int)textureWH.Y;
            int second = Y2 / (int)textureWH.Y;
            if (first == second)
                return true;
            return false;
        }

        private Vector2 PlayerPosition(int Y, int X)
        { 
            PlayerStart = new Vector2(X * textureWH.X, Y * textureWH.Y);
            return PlayerStart;
        }

        public Vector2 GetPlayerSpawn()
        {
            return PlayerStart;
        }

        private Vector2 EnemySpawnPosition(int Y, int X)
        {
            return new Vector2(X * textureWH.X, Y * textureWH.Y);
        }

        private Vector2 CollectibleSpawnPosition(int Y, int X)
        {
            return new Vector2(X * textureWH.X + 40, Y * textureWH.Y + 40);
        }

    }
}
