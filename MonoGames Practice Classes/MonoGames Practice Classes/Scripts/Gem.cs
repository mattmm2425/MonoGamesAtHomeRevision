using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class Gem : PickUp
    {
        public Gem(Vector2 levelPosition, Player playerParam, Rectangle SpriteDimensions) : base(levelPosition, playerParam, SpriteDimensions)
        {
            Score = 100;
            IsActive = true;
        }

    }
}
