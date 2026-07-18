
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Manytale
{
    public static class Graphic
    {
        public static SpriteBatch spriteBatch;
        public static Application application;
        public static GraphicsDevice graphicsDevice;
        public static Texture2D pixel;
        public static void Init(Application application)
        {
            spriteBatch = application._spriteBatch;
            Graphic.application = application;
            graphicsDevice = application.GraphicsDevice;
            pixel = new Texture2D(application.GraphicsDevice,1,1);
            pixel.SetData(new Color[] { Color.White });
        }

        public static void DrawLine(Point point1,Point point2,Color color,float thickness = 1)
        {
            Point dir = point1 - point2;

            float len = MathF.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
            float angle = MathF.Atan2(dir.Y, -dir.X);
            spriteBatch.Draw(pixel, new Rectangle(point1.X, point1.Y, (int)len, (int)thickness), 
                                    new Rectangle(0, 0, 1, 1), color, -angle, new Vector2(0, thickness / 2), SpriteEffects.None, 0);
        }
        public static void DrawText(string text, Point position, Color color, SpriteFont font)
        {
            spriteBatch.DrawString(font, text, position.ToVector2(), color);
        }
        public static void DrawText(string text,Point position,Color color)
        {
            DrawText(text, position, color, Fonts.defaultFont);
        }
        public static void DrawRectangle(Point position,Point size, Color color,Color backColor,int thickness = 1)
        {
            spriteBatch.Draw(pixel, new Rectangle(position, size), backColor);

            DrawLine(position, position + new Point(size.X, 0), color, thickness);
            DrawLine(position + new Point(size.X, 0), position + new Point(size.X, size.Y), color,thickness);

            DrawLine(position, position + new Point(0, size.Y), color, thickness);
            DrawLine(position + new Point(0, size.Y), position + new Point(size.X, size.Y), color, thickness);
        }
        public static void DrawRectangle(Point position, Point size,Color color)
        {
            spriteBatch.Draw(pixel, new Rectangle(position, size), color);
        }
       

        public static void DrawCircle(Point position,int radius,Color color, int thickness = 1)
        {
            int k = 100;
            Point point = new Point(0, radius);
            for(int i =0;i <= k; i++)
            {
                double angle = (Math.PI * 2) * (i / (double)k);
                int x = (int)(Math.Sin(angle) * radius);
                int y = (int)(Math.Cos(angle) * radius);
                Point point2 = new Point(x, y);
                DrawLine(position + point, position + point2, color, thickness);
                point = point2;

            }
        }
        public static void DrawArc(Point position, int radius,double angleStart, double angleEnd, Color color, int thickness = 1)
        {
            int k = 100;
            Point point;
            int indexStart = (int)(angleStart / (Math.PI * 2) * k);
            int indexEnd = (int)(angleEnd / (Math.PI * 2) * k);

            int i = indexStart;
            {
                double angle = (Math.PI * 2) * (i / (double)k);

                int x = (int)(Math.Sin(angle) * radius);
                int y = (int)(-Math.Cos(angle) * radius);
                point = new Point(x, y);
            }
            for (i = indexStart; i <= indexEnd; i++)
            {
                double angle = (Math.PI * 2) * (i / (double)k);
                int x = (int)(Math.Sin(angle) * radius);
                int y = (int)(-Math.Cos(angle) * radius);
                Point point2 = new Point(x, y);
                DrawLine(position + point, position + point2, color, thickness);
                point = point2;

            }
        }
        public static void DrawTexture(Texture2D texture,Rectangle rectangle,Color color)
        {
            spriteBatch.Draw(texture,rectangle,color);
        }
    }
}
