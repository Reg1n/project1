using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public static class BTG
    {
        public const int width = 32;
        private static GraphicsDevice gd;
        private static Noise noise;
        private static float topLight = 1;
        private static float leftLight = 0.6f;
        private static float rightLight = 0.8f;
        public static void Init(GraphicsDevice gd)
        {
            BTG.gd = gd;
            noise = new Noise(208);
        }
        public static Texture2D Generate(int state, BlockTexture gen)
        {
            Texture2D texture = new Texture2D(gd, width, width);

            Color[] buffer = new Color[width * width];


            for(int i = 0; i < width; i++) 
            {
                for (int j = 0; j < width; j++)
                {
                    buffer[j + i * width] = new Color(0, 0, 0, 0);
                }
            }
            float w = width / 2;

            bool[] outlines = new bool[9];
            for (int i = 0; i < 9; i++) outlines[i] = true;

            if (state == 1)
            {
                outlines[0] = outlines[4] = false;
            }
            if (state == 2)
            {
                outlines[1] = outlines[6] = false;
            }
            if (state == 3)
            {
                outlines[0] = outlines[4] = outlines[1] = outlines[6] = false;
            }
            if (state == 4)
            {
                outlines[7] = outlines[8] = false;
            }
            if (state == 5)
            {
                outlines[7] = outlines[8] = outlines[0] = outlines[4] = false;
            }
            if (state == 6)
            {
                outlines[7] = outlines[8] = outlines[1] = outlines[6] = false;
            }
            if (state == 7)
            {
                outlines[7] = outlines[8] = outlines[0] = outlines[4] = outlines[1] = outlines[6] = false;
            }

            for (float i = 0; i < w; i++)//t
            {
                for (float j = 0; j <= w; j++)
                {
                    Vector2 x = new Vector2(1, 0.5f);
                    Vector2 y = new Vector2(1, -0.5f);

                    Vector2 pos = x * i + y * j;
                    Color c = gen.Surface(1-j / w, 1, i / w) * topLight;
                    c.A = 255;
                    if (i <= 0f && outlines[0]) c = Color.Black;
                    if (j > w - 1 && outlines[1]) c = Color.Black;
                    SetPixel(buffer, (int)(pos.X), (int)(width / 4 + pos.Y), c);
                }
            }
            for (float i = 0.5f; i < w; i++)//l
            {
                for (float j = 0.5f; j < w; j++)
                {
                    Vector2 x = new Vector2(1, 0.5f);
                    Vector2 y = new Vector2(0, 1);

                    Vector2 pos = x * i + y * j;

                    Color c = gen.Surface(1, 1-j / w, i / w) * leftLight;
                    c.A = 255;
                    if (i <= 1f && outlines[4]) c = Color.Black;                    
                    if (j > w - 1 && outlines[7]) c = Color.Black;
                    SetPixel(buffer, (int)pos.X, width / 4 + (int)pos.Y, c);
                }
            }

            for (float i = -0.5f; i < w; i++)//r
            {
                for (float j = -0.5f; j < w; j++)
                {
                    Vector2 x = new Vector2(1, -0.5f);
                    Vector2 y = new Vector2(0, 1);

                    Vector2 pos = x * i + y * j;
                    Color c = gen.Surface(1-i / w, 1-j / w, 1) * rightLight;
                    c.A = 255;
                    if (i > w - 1 && outlines[6]) c = Color.Black;
                    if(j > w - 1 && outlines[8]) c = Color.Black;
                    SetPixel(buffer, width / 2 + (int)pos.X, width - width / 2 + (int)pos.Y, c);
                }
            }
    
            texture.SetData(buffer);
            
            return texture;
        }
        public static void SetPixel(Color[] buffer, int x, int y,Color c, int width = 32)
        {
            buffer[x + y * width] = c;
        }

        public static Color Surface(float  x, float y, float z)
        {   
            return new Color(x, y, z);
        }
    }
}
