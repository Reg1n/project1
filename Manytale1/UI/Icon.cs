using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale.UI.Custom
{
    public class Icon : UIElement
    {
        Rectangle textureRect;
        public Icon(Handler handler,Rectangle textureRect) : base(handler)
        {
            this.textureRect = textureRect; 
        }
        public override void Draw(float deltaTime)
        {
            Color color = Color.White;

            Graphic.DrawRectangle(position, size, color, Color.Black);

            //Graphic.spriteBatch.Draw(Textures., new Rectangle(position, size), textureRect, color);
            base.Draw(deltaTime);
        }
    }
}
