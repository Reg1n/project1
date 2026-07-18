using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public class BlockTexture
    {
        public Color lineColor = Color.Black;

        public virtual Color Surface(float x,float y,float z)
        {
            return new Color(x, y, z);
        }
    }
}
