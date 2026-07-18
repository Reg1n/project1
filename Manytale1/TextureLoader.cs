using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public static class Textures
    {
        public static Texture2D grass;
        
    }
    public static class Fonts
    {
        public static SpriteFont defaultFont;
        public static SpriteFont monospace;
    }
    public static class TextureLoader
    {
        public static readonly List<Texture2D> textures = new List<Texture2D>();
        public static readonly List<SpriteFont> fonts = new List<SpriteFont>();

        
        public static Texture2D AddTexture(ContentManager content,string path)
        {
            Texture2D texture = content.Load<Texture2D>(path);
            textures.Add(texture);
            return texture;
        }
        public static SpriteFont AddFont(ContentManager content, string path)
        {
            SpriteFont font = content.Load<SpriteFont>(path);
            fonts.Add(font);
            return font;
        }
        public static void LoadFonts(ContentManager content)
        {
            Fonts.defaultFont = AddFont(content, "SchprotnyaFont");
            Fonts.monospace = AddFont(content, "monospace");
        }
        public static void AddBlockTexture(BlockTexture texture, out Texture2D pointer, GraphicsDevice graphicsDevice)
        {
            pointer = new Texture2D(graphicsDevice, BTG.width*8, BTG.width);
            Color[] buffer = new Color[BTG.width * BTG.width * 8];

            for (int i = 0; i < 8; i++) 
            {
                Texture2D v = BTG.Generate(i, texture);
                Color[] state = new Color[BTG.width * BTG.width];
                v.GetData(state);
                for (int j = 0; j < BTG.width; j++) 
                {
                    for (int k = 0; k < BTG.width; k++)
                    {
                        BTG.SetPixel(buffer, i*BTG.width+j, k, state[Chunk.index(j, k, 0, BTG.width)], BTG.width*8);
                    }
                }
            }
            pointer.SetData(buffer); 
        }
        public static void LoadTextures(ContentManager content,GraphicsDevice graphicsDevice)
        {
            AddBlockTexture(new GrassTexture(), out Textures.grass, graphicsDevice);
        }
    }
}
