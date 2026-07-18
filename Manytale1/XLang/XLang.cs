using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public static class XLang
    {
        public static List<Token> tokensTypes = new List<Token>();
        public static void Init()
        {
            tokensTypes = new List<Token>
            {
                new StringToken(),
                new OperatorToken(),
                new NumberToken(),
                new Parenthesis(),
                new NameToken(),
            };
        }
        public static void Build(string code)
        {
            string workString = "";
            
            for(int i = 0; i < code.Length; i++)
            {
                if (code[i] == '"')
                {
                    do
                    {
                        workString += code[i];

                        if (i+1 >= code.Length) return;
                        i++;
                    }
                    while (code[i] != '"');
                }
                if (code[i] == '\n')
                {
                   // workString += ' ';
                }
                if ("\t\r\n;".Contains(code[i]) == false)
                {
                    workString += code[i];
                }
                else
                {
                    workString += ' ';
                }
               
            }
            Console.WriteLine(workString);

            List<Token> tokens = new List<Token>();
            int offset = 0;


            while (offset < workString.Length)
            {
                if (workString[offset] == ' ')
                {
                    offset += 1;
                    continue;
                }
                for(int i =0;i< tokensTypes.Count;i++)
                {
                    Token token = tokensTypes[i];
                    if (offset >= workString.Length) break;

                    if (token.Recognize(workString, ref offset, out Token copy))
                    {
                        tokens.Add(copy);
                        Console.WriteLine(copy);
                        i = 0;
                    }
                }
            }
            Console.WriteLine(tokens.Count);
        }

    }
}
