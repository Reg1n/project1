using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public enum ParenthesisType
    {
        Open,
        Close,
    }
    public class Parenthesis : Token
    {
        ParenthesisType parenthesisType;
        public Parenthesis() : base()
        {
            name = "parenthesis";
        }
        public override bool Recognize(string code, ref int offset, out Token copy)
        {
            if ("()".Contains(code[offset]))
            {
                Parenthesis parenthesis = new Parenthesis();

                if (code[offset] == '(') parenthesis.parenthesisType = ParenthesisType.Open;
                else { parenthesis.parenthesisType = ParenthesisType.Close; }
                offset += 1;
                copy = parenthesis;
                return true;
            }
            copy = null;
            return false;
        }
        public override string ToString()
        {
            return name + " " + parenthesisType;
        }
    }
}
