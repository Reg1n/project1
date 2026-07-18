using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    class StringToken : Token
    {
        string value;
        public StringToken()
        {
            name = "String";
        }
        public override bool Recognize(string code, ref int offset, out Token copy)
        {
           if(code[offset] == '"')
           {
                string value = "";
                offset += 1;
                while(code[offset] != '"')
                {
                    value += code[offset];
                    offset += 1;

                }
                offset += 1;
                StringToken str = new StringToken();
                str.value = value;
                copy = str;
                return true;
           }
           copy = null;
           return false;
        }
        public override string ToString()
        {
            return name + " " + value;
        }
    }
}
