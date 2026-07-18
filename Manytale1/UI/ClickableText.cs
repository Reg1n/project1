using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Manytale
{
    public class ClickableText : UIElement
    {
        public string text;
        public Color color;
        public ClickableText(Handler handler,string text) : base(handler)
        {
            name = "clickable_text";
            this.text = text;
        }
        public override void Update(float deltaTime)
        {
            size = Fonts.defaultFont.MeasureString(text).ToPoint();
          
            if (hovering)
            {
                if (Input.MouseButtonPress(0))
                {
                    color = Color.Aqua;
                }
                else
                {
                    color = Color.Yellow;
                }
            }
            else
            {
                color = Color.White;
            }
            base.Update(deltaTime);
        }
        public override void Draw(float deltaTime)
        {
            Graphic.DrawText(text, position, color);
            base.Draw(deltaTime);
        }

    }
}
