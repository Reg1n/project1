using Manytale;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale1.MapRender
{
    public class Camera
    {
        public float approximation = 2;
        public Vector2 position;
        Handler handler;
        SpriteBatch sp;
        public Camera(Handler handler)
        {
            this.handler = handler;
            sp = handler.app._spriteBatch;
            position = new Vector2(0, 0);
        }
        public Vector2 ScreenToView(Point p)
        {
            Vector2 ws = handler.app.WindowSize.ToVector2();
            ws = new Vector2(ws.X / 2f, ws.Y / 2f);

            Vector2 pos = (p.ToVector2()-ws) / approximation;
            //pos = new Vector2(p.X / approximation, p.Y / approximation);
            pos += position;
            
            return pos;
        }
        public Vector3 RayCast(Point pos,bool inner)//return blockIndex;
        {
            Vector2 mpos = handler.camera.ScreenToView(pos);
            Vector3 worldPos = ScreenToWorld(mpos) / (BTG.width);

            worldPos.X += (Chunk.width - 1);
            worldPos.Y += (Chunk.width - 1);
            worldPos.Z += (Chunk.width - 1);


            float x = (worldPos.X) - (int)worldPos.X;
            float y = (worldPos.Y) - (int)worldPos.Y;
            bool d;
            d = x > y;
            if (inner)
            {
                Console.WriteLine("dest");
                while (true)
                {
                    if (worldPos.Z == 0) return worldPos;
                    if (handler.GetBlock(worldPos + new Vector3(0, 0, -1)) != 0)
                    {
                        return worldPos + new Vector3(0, 0, -1);
                    }
                    else if (handler.GetBlock(worldPos + new Vector3(-1, 0, -1)) != 0 && !d)
                    {
                        return worldPos + new Vector3(-1, 0, -1);
                    }
                    else if (handler.GetBlock(worldPos + new Vector3(0, -1, -1)) != 0 && d)
                    {
                        return worldPos + new Vector3(0, -1, -1);
                    }
                    else if (handler.GetBlock(worldPos + new Vector3(-1, -1, -1)) != 0)
                    {
                        return worldPos + new Vector3(-1, -1, -1);
                    }
                    worldPos.X -= 1;
                    worldPos.Y -= 1;
                    worldPos.Z -= 1;
                }
            }
            while (true)
            {
                if (worldPos.Z == 0) return worldPos;
                if (handler.GetBlock(worldPos + new Vector3(0, 0, -1)) != 0)
                {
                    return worldPos;
                }
                else if((handler.GetBlock(worldPos + new Vector3(-1, 0, -1)) != 0 && !d) ||
                        (handler.GetBlock(worldPos + new Vector3(0, -1, -1)) != 0 && d))
                {
                    return worldPos + new Vector3(0, 0, -1);
                }
                else if(handler.GetBlock(worldPos + new Vector3(-1, -1, -1)) != 0)
                {
                    if (d)
                        return worldPos + new Vector3(0, -1, -1);
                    else
                        return worldPos + new Vector3(-1, 0, -1);
                }
                    worldPos.X -= 1;
                worldPos.Y -= 1;
                worldPos.Z -= 1;  
              //  i--;
            }

            return worldPos;
        }
        public static Vector3 ScreenToWorld(Vector2 point)
        {
            Vector3 c = new Vector3();
            float width = BTG.width;
            point.Y *= 2;
            c.X = -(point.X - point.Y);
            c.Y = (point.X + point.Y);
            return c;
        }
        public void Draw(Texture2D texture, Vector2 position)
        {
            Draw(texture, position, new Rectangle(0, 0, texture.Width, texture.Height));
        }
        public void Draw(Texture2D texture, Vector2 position,Rectangle textureRect)
        {
            float approx = approximation;
            Vector2 ws = handler.app.WindowSize.ToVector2();
            ws = new Vector2(ws.X / 2f, ws.Y / 2f);

            //position *= approximation;
            Point size = new Point((int)(texture.Width * approx), (int)(texture.Height * approx));
            Vector2 pos = ws + approx * (-this.position + position);

            Point p = new Point((int)MathF.Round(pos.X), (int)MathF.Round(pos.Y));

            Rectangle rect = new Rectangle(p, size);
            // if (rect.X > ws.X  || rect.Y > ws.Y) return;
            rect.Size = new Point((int)(textureRect.Width * approx), (int)(texture.Height * approx));
            sp.Draw(texture, rect, textureRect, Color.White);

        }

    }
}
