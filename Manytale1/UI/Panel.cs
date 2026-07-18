using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public class Panel : UIElement
    {
        public static Color color1 = new Color(70, 70, 70);
        public static Color color2 = new Color(10, 10, 10);

        public Panel(Handler handler) : base(handler)
        {
        }
        public void DrawInnerBorder(Rectangle rect)
        {
            Graphic.DrawRectangle(rect.Location, rect.Size,Color.White,Color.Black);
        }
        public override void Draw(float deltaTime)
        {
            Graphic.DrawRectangle(position,size,Color.White, Color.Black);
            base.Draw(deltaTime);

        }
    }
}
