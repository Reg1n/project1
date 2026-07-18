using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    class NameToken : Token
    {
        public string value;
        public NameToken() : base()
        {
            name = "Name";
        }
        public override bool Recognize(string code, ref int offset, out Token copy)
        {
            string name = "";
            for(; offset < code.Length && code[offset] != ' '; offset++)
            {
                if ((code[offset] >= 'a' && code[offset] <= 'z') ||
                    (code[offset] >= 'A' && code[offset] <= 'Z') ||
                    (code[offset] >= '0' && code[offset] <= '9') ||
                    "_".Contains(code[offset]))
                {
                    name += code[offset];
                }
                else
                {
                    if (name.Length == 0)
                    {
                        copy = null;
                        return false;
                    }
                    offset -= 1;

                    break;
                }
            }
           
            offset += 1;
            NameToken nameToken = new NameToken();
            nameToken.value = name;
            copy = nameToken;

            return name.Length != 0;
        }
        public override string ToString()
        {
            return name + " " + "{" + value + "}";
        }
    }
}
