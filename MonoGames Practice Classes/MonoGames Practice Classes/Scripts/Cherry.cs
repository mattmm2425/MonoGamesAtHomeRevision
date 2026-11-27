using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace MonoGames_Practice_Classes.Scripts
{
    internal class Cherry : PickUp
    {

        public Cherry(Vector2 levelPosition, Player playerParam, Rectangle SpriteDimensions) : base(levelPosition, playerParam, SpriteDimensions)
        {
            Score = 10;
            IsActive = true;
        }
    }
}
