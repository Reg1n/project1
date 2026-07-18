using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public class Token 
    {
        public string name;
        public Token()
        {

        }
        public virtual bool Recognize(string code, ref int offset, out Token copy)
        {
            copy = null;
            return false;
        }
    }
}
