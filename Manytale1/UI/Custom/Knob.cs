using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

using System;

namespace Manytale.UI.Custom
{
    public class Knob : UIElement
    {
        public double value = 0;
        public double maxValue = 5;
        public double minValue = -5;
        public double valuePerCircle = 10;
        public Knob(Handler handler) : base(handler)
        {
            onHover += Knob_onHover;
            onEnter += Knob_onEnter; ;
        }

        private void Knob_onEnter()
        {
            mouseScroll = Mouse.GetState().ScrollWheelValue;
        }

      

        int mouseScroll = 0;

        private void Knob_onHover()
        {
            float delta = Mouse.GetState().ScrollWheelValue - mouseScroll;
            mouseScroll = Mouse.GetState().ScrollWheelValue;
            value += delta / valuePerCircle * 0.02;
        }
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);
            value = Math.Min(value, maxValue);
            value = Math.Max(minValue, value);
        }
        public override void Draw(float deltaTime)
        {
            base.Draw(deltaTime);
            Point center = position + new Point(size.X / 2);
            int r = size.X / 2;
            double angle = (Math.PI * 2) * (value / valuePerCircle);

            Color color = Color.White;
            if (hovering) color = Color.Yellow;

            Graphic.DrawCircle(center, r, color);
           // Graphic.DrawCircle(center, r-4, Color.White);

            double start = Math.Min(angle, 0);
            double end = Math.Max(angle, 0);

            Graphic.DrawArc(center, r - 2, start, end, Color.Red, 1);
            Graphic.DrawArc(center, r - 3, start, end, Color.Red, 1);
            Graphic.DrawArc(center, r - 4, start, end, Color.Red, 1);

            Graphic.DrawCircle(center, r - 5, new Color(100,100,100),1);

            int x = (int)(Math.Sin(angle) * (r-5));
            int y = (int)(-Math.Cos(angle) * (r-5));


            Graphic.DrawLine(center, center + new Point(x, y), Color.White, 1);
        }

    }
}
