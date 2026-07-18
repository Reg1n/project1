using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public enum TextAlign
    {
        Left,
        Center,
        Right,
    }
    public class Button : UIElement
    {
        public Button(Handler handler) : base(handler)
        {
            border = 3;
        }
        public string text = "";

        public override void Update(float deltaTime)
        {
            if (enabled)
            {
                base.Update(deltaTime);
            }
        }
        public void SetText(string text)
        {
            this.text = text;
        }
        public override void DisplayOutLine()
        {
            if (enabled)
            {
               // DisplayBorderElement(position - new Point(pixelSize - 1, pixelSize - 1), size + new Point(pixelSize * 2 - 2, pixelSize * 2 - 2), Textures.UI, border, new Point(0, 18), new Point(18, 18), new Color(255, 255, 0));
            }
        }
        public override void Draw(float deltaTime)
        {
            base.Draw(deltaTime);
            Point rectSize = new Point(16,16);
            int b = border * pixelSize;
            Color color = Color.White;
            Color backColor = Color.Black;
            if (enabled)
            {
                if (hovering)
                {
                    backColor = new Color(20, 20, 20);
                }

                if (mousePress == false)
                {
                    color = Color.White;
                }
                if (mousePress == true)
                {
                    color = Color.Yellow;
                }


            }
            else
            {
                color = Color.Gray;
            }
            Graphic.DrawRectangle(position, size, color, backColor);

            if (text != "")
            {
                SpriteFont font = Fonts.defaultFont;
                Point center = new Point(size.X / 2, size.Y / 2 + pixelSize / 2);
                Graphic.DrawText(text, (position + center) - (font.MeasureString(text) / 2).ToPoint(),color);
              //  Daw_test_2._spriteBatch.DrawString(font, text,, Color.Black);
            }
            DrawChilds(deltaTime);
        }
    }
}