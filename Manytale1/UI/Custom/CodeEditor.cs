using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public class TextEditor : Container
    {
        public string text;
        int cursorPosition = 0;
        bool focused = false;
        public Point symbolSize;
        int line = 0;
        int maxline = 0;

        int maxCursorPos;
        Point selectedField;
        public TextEditor(Handler handler, UIElement parent, Point fieldSize) : base(handler, parent, fieldSize)
        {
            text = "";
            onClick += TextEditor_onClick;
            onHover += TextEditor_onHover;
            symbolSize = Fonts.monospace.MeasureString("a").ToPoint();
        }

        private void TextEditor_onHover()
        {
            if (Input.MouseButtonDown(0))
            {
                Point pos = Input.MousePosition() - position;
                Point symbolPos = new Point((int)MathF.Round(pos.X / (float)symbolSize.X), pos.Y / symbolSize.Y);
                SetCursor(symbolPos.Y, symbolPos.X);
                selectedField = new Point(0, 0);

                selectedField.X = cursorPosition;
            }
            if (Input.MouseButtonPress(0))
            {
                Point pos = Input.MousePosition() - position;
                Point symbolPos = new Point((int)MathF.Round(pos.X / (float)symbolSize.X), pos.Y /symbolSize.Y);
                SetCursor(symbolPos.Y, symbolPos.X);
                selectedField.Y = cursorPosition;
            }
        }

        private void TextEditor_onClick()
        {
            if (handler.focusedItem == null && hovering)
            {
                handler.app.Window.TextInput -= Window_TextInput;
                handler.app.Window.TextInput += Window_TextInput;
                focused = true;
             
            }
            
        }
        public override void DrawInContainer(float deltaTime)
        {
            base.DrawInContainer(deltaTime);
            Point symbolPos = new Point(0, 0);
          
            line = 0;
            for(int i = 0; i < text.Length; i++)
            {
                Point drawPos = new Point(symbolPos.X * symbolSize.X, symbolPos.Y * symbolSize.Y);
                if (text[i] == 13)
                {
                    symbolPos.Y += 1;
                    symbolPos.X = 0;
                    if (i < cursorPosition)
                    {
                        line = 0;
                    }
                    continue;
                }
                if (i == cursorPosition - 1)
                    Graphic.DrawLine(position + new Point(line * symbolSize.X + symbolSize.X, drawPos.Y + 6), position + new Point(line * symbolSize.X + symbolSize.X, drawPos.Y + 6 + symbolSize.Y), new Color(100, 100, 100), 1);

                if((i >= selectedField.X && i < selectedField.Y) ||
                   (i >= selectedField.Y && i < selectedField.X))
                {
                    Point p = position + drawPos - offset.ToPoint();
                    Graphic.DrawRectangle(p, symbolSize, new Color(30, 30, 30), new Color(30, 30, 30));
                }
                Graphic.DrawText(text[i].ToString(), position + drawPos - offset.ToPoint(), Color.White, Fonts.monospace);
                if (i < cursorPosition)
                {
                    line += 1;
                }
                symbolPos.X += 1;
        
            }
            if (maxline == -1) maxline = line;
        }
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);
            if (Input.KeyDown(Keys.Right))
            {
                cursorPosition += 1;
                maxline = -1;
                selectedField = new Point(0, 0);

            }
            if (Input.KeyDown(Keys.Left))
            {
                cursorPosition -= 1;
                maxline = -1;
                selectedField = new Point(0, 0);
            }
            
            if (Input.KeyDown(Keys.Up))
            {
                cursorPosition -= line+1;

                while (cursorPosition > 0 && text[cursorPosition-1] != 13)
                    cursorPosition--;
                for (int i = 0; i < maxline && cursorPosition >= 0 && cursorPosition+1 < text.Length && text[cursorPosition] != 13; i++)
                    cursorPosition += 1;
                selectedField = new Point(0, 0);

            }
            if (Input.KeyDown(Keys.Down))
            {
                while (cursorPosition < text.Length && cursorPosition-1 >= 0 && text[cursorPosition-1] != 13)
                    cursorPosition++;
                for (int i = 0; i < maxline && cursorPosition >= 0 && cursorPosition + 1 < text.Length && text[cursorPosition] != 13; i++)
                    cursorPosition += 1;
                selectedField = new Point(0, 0);

            }
            cursorPosition = Math.Min(cursorPosition, text.Length);
            cursorPosition = Math.Max(cursorPosition, 0);
        }
        public void SetCursor(int line, int row)
        {
            if (text == "") return;
            int l = 0;
            cursorPosition = 0;
            for(int i = 0; i < text.Length; i++)
            {
                if (l == line)
                {
                    cursorPosition = i;
                    for (int j = 0; j < row && cursorPosition < text.Length && text[cursorPosition] != 13;j++)
                    {
                        cursorPosition +=1;
                    }
                    return;
                }
                if (text[i] == 13) l++;
               
            }
            cursorPosition = text.Length;
            
            
        }
     
        private void Window_TextInput(object sender, TextInputEventArgs e)
        {
            int cursorPos = cursorPosition;
            if(selectedField != new Point(0, 0))
            {
                int start = Math.Min(selectedField.X, selectedField.Y);
                int end = Math.Max(selectedField.X, selectedField.Y);

                text = text.Remove(start, end-start);
                cursorPosition = selectedField.X;
                selectedField = new Point(0, 0);
                if (e.Key == Keys.Delete || e.Key == Keys.Back) return;
            }
            if(e.Key == Keys.Tab)
            {
                text = text.Insert(cursorPosition, "    ");
                cursorPosition += 4;
                return;
            }
            if (e.Key == Keys.Escape)
            {
                focused = false;
                handler.app.Window.TextInput -= Window_TextInput;

                return;
            }
            if (e.Key == Keys.Back)
            {
                if (text.Length > 0 && cursorPosition != 0)
                {
                    text = text.Remove(cursorPosition - 1, 1);
                    cursorPosition -= 1;
                }
                return;
            }
            if (e.Key == Keys.Delete)
            {
                if (text.Length > 0 && text.Length > cursorPosition)
                {
                    text = text.Remove(cursorPosition, 1);
                   
                }
                return;
            }
            text = text.Insert(cursorPosition, e.Character.ToString());
            cursorPosition += 1;
            if (cursorPos != cursorPosition)
            {
                maxline = -1;
            }
        }
    }

    public class CodeEditor : UIWindow
    {
        TextEditor container;
        int padding = 15;
        int padding2 = 30;
        Button build;
        public CodeEditor(Handler handler) : base(handler)
        {
            container = new TextEditor(handler, this, new Point(100, 100));
            AddChild(container);
            name = "Script";

            build = new Button(handler);
            build.SetText("Build");
            build.onClick += Build_onClick;
            AddChild(build);
         //   Graphic.DrawText("saa);");
        }

        private void Build_onClick()
        {
            XLang.Build(container.text);
        }

        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);
            build.size = new Point(150, 30);
            build.position = position + new Point(0, upEdge) + new Point(padding);
        }
        public override void DrawInside(float deltaTime)
        {
            container.size = size-new Point(padding*2)-new Point(container.scrollbarWidth, padding2 + upEdge);
            container.position = position + new Point(padding) + new Point(0, upEdge + padding2);
            base.DrawInside(deltaTime);
        }
    }
}