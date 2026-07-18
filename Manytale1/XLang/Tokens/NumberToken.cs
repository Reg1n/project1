using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    class NumberToken : Token
    {
        float value;
        public NumberToken()
        {
            name = "Number";
        }
        public override bool Recognize(string code, ref int offset, out Token copy)
        {
            
            if(code[offset] >= '0' && code[offset] <= '9')
            {
                string number = "";
                while(code[offset] >= '0' && code[offset] <= '9')
                {
                   
                    number += code[offset];
                    offset += 1;
                    if (offset >= code.Length)
                    {
                        copy = null;
                        return false;
                    }
                }
                NumberToken numberToken = new NumberToken();
                numberToken.value = float.Parse(number);
                copy = numberToken;
                return true;
            }
            copy = null;
            return false;
        }
        public override string ToString()
        {
            return name+ " " + value;
        }
    }
}
