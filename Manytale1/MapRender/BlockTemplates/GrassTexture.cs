using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public class GrassTexture : BlockTexture
    {
        Color grassColor = new Color(48, 113, 40);
        Color dirtColor = new Color(70, 49, 41);

        

        Noise noise = new Noise();


        public GrassTexture()
        {
            lineColor = new Color(0, 25, 0);  
        }
        public override Color Surface(float x, float y, float z)
        {
            Vector3 p = new Vector3(x, y, z);
            float a = noise.Evaluate(p*2)+y*4-2f;
            float i = 0.9f + noise.Evaluate(p*7) * 0.1f;

            

            if (a > 0) return grassColor*i;
            else return dirtColor;

        }
    }
}
