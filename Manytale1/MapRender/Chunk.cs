using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public class DisplayData
    {
        public Texture2D texture;
        public Rectangle rect;
        
    }
    public class Chunk
    {
        public const int width = 64;
        Handler handler;
        SpriteBatch sp;
        public int[] blocks = new int[width*width*width];
        DisplayData[] buffer = new DisplayData[width * width * width];

        Noise noise = new Noise();
        BlockTexture blockTexture;
        public Chunk(Handler handler)
        {
            this.handler = handler;
            sp = handler.app._spriteBatch;
            blockTexture = new GrassTexture();

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    for (int k = 0; k < width; k++)
                    {
                        if (k < 3+3 * noise.Evaluate(new Vector3(i, j, 0) / 30))
                        {
                            blocks[index(i, j, k)] = 1;
                            
                        }
                    }
                }
            }
           

          

        }
        public void Awake()
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    for (int k = 0; k < width; k++)
                    {
                        if (k < 5 + 3 * noise.Evaluate(new Vector3(i, j, 0) / 30))
                        {
                            if (blocks[index(i, j, k)] == 1 )
                            {
                                if (blocks[index(i, j, k + 1)] == 0 ||
                                    blocks[index(i, j + 1, k)] == 0 ||
                                    blocks[index(i + 1, j, k)] == 0)
                                {
                                    Refresh(new Vector3(i, j, k));
                                }
                               
                            }
                        }
                    }
                }
            }
            SetBlock(new Vector3(0, 0, 0), 1);
        }
        public void SetBlock(Vector3 pos,int v)
        {
            int i = index((int)pos.X, (int)pos.Y, (int)pos.Z);
            
            if (i >= blocks.Length || i < 0) return;

            blocks[i] = v;
            Refresh(pos);


            Refresh(pos + new Vector3(0, 0, 1));
            Refresh(pos + new Vector3(0, 0, -1));
            Refresh(pos + new Vector3(1, 0, 0));
            Refresh(pos + new Vector3(-1, 0, 0));
            Refresh(pos + new Vector3(0, 1, 0));
            Refresh(pos + new Vector3(0, -1, 0));
        }
        public void Refresh(Vector3 pos)
        {
            int i = index((int)pos.X, (int)pos.Y, (int)pos.Z);
            if (i >= blocks.Length || i < 0) return;

            DisplayData data = new DisplayData();
            data.texture = Textures.grass;
            data.rect = new Rectangle(0, 0, 32, 32);
            int state = 0;
            if (handler.GetBlock(pos + new Vector3(0, -1, 0)) == 1)
            {
                state += 0b001;
            }
            if (handler.GetBlock(pos + new Vector3(-1, 0, 0)) == 1)
            {
                state += 0b010;

            }
            if (handler.GetBlock(pos + new Vector3(0, 0, -1)) == 1)
            {
                state += 0b100;
            }
            data.rect = new Rectangle(32*state, 0, 32, 32);


            buffer[i] = data;
           
        }
        public void Update(float deltaTime)
        {
            if (Input.MouseButtonDown(0))
            {
                Vector3 pos;
                if (Input.KeyPressed(Keys.LeftShift))
                    pos = handler.camera.RayCast(Input.MousePosition(), true);
                else pos = handler.camera.RayCast(Input.MousePosition(),false);

                Console.WriteLine(pos);
                if (Input.KeyPressed(Keys.LeftShift))
                {
                    SetBlock(pos, 0);
                }
                else
                {
                    SetBlock(pos, 1);

                }
            }
            
        }

      
        public static int index(int x,int y,int z,int width = 32)
        {
            return x + y * width + z * width * width;
        }
        public static int index(int x, int y, int z)
        {
            return index(x, y, z, width);
        }
        public static Vector2 WorldToScreen(Vector3 pos)
        {
            Vector2 x = new Vector2(1.0f, -0.5f);
            Vector2 y = new Vector2(1.0f, 0.5f);
            Vector2 z = new Vector2(0, 1f);

            Vector2 p = x * pos.X + y * pos.Y + z * pos.Z;
            return p;
        }
      
        public void Draw(float deltaTime)
        {
            handler.app._spriteBatch.Draw(buffer[0].texture, new Rectangle(Input.MousePosition(), new Point(16, 16)), buffer[0].rect, Color.White);
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    for (int k = 0; k < width; k++) 
                    {
                        if (blocks[index(i, j, k)] != 0)
                        {
                            if (blocks[index(i, j, k + 1)] == 0 ||
                                   blocks[index(i, j + 1, k)] == 0 ||
                                   blocks[index(i + 1, j, k)] == 0)
                            {
                                Texture2D tex = buffer[index(i, j, k)].texture;
                                Rectangle rect = buffer[index(i, j, k)].rect;
                                if (tex != null)
                                {
                                    int w = BTG.width;
                                    handler.camera.Draw(tex, -new Vector2(w / 2, w / 2) + Chunk.WorldToScreen(new Vector3(-i, j, -k) * (w / 2f)), rect);
                                }
                            }
                           
                        }
                    }
                  
                }
            }
        }
    }
}
