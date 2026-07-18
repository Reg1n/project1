using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale.UI
{
    public class InputField : UIElement
    {
        public string value = "";
        bool digital;
        int cursorPosition = 0;
        public InputField(Handler handler,bool digital = false) : base(handler)
        {
            this.digital = digital;
            onClick += InputField_onClick;
        }
        bool focused = false;
        private void InputField_onClick()
        {
            if (handler.focusedItem == null && hovering)
            {
                handler.app.Window.TextInput -= Window_TextInput;
                handler.app.Window.TextInput += Window_TextInput;
                focused = true;
                SetFocus();
                cursorPosition = value.Length;
            }

        }
        
        public override void Update(float deltaTime)
        {
           // len = value.Length;
           
            base.Update(deltaTime);
            
            if (Input.KeyDown(Keys.Right))
            {
                cursorPosition += 1;
            }
            if (Input.KeyDown(Keys.Left))
            {
                cursorPosition -= 1;
            }
            cursorPosition = Math.Min(cursorPosition, value.Length);
            cursorPosition = Math.Max(cursorPosition, 0);


            if (!hovering && Input.MouseButtonDown(0))
            {
                focused = false;
                handler.app.Window.TextInput -= Window_TextInput;
            }
        }

        private void Window_TextInput(object sender, TextInputEventArgs e)
        {
           
            //Console.WriteLine(e);
           

            if (e.Key == Keys.Escape || e.Key == Keys.Enter)
            {
                focused = false;
                handler.app.Window.TextInput -= Window_TextInput;
               
                return;
            }
            if (e.Key == Keys.Back)
            {
                if (value.Length > 0)
                {
                    value = value.Remove(cursorPosition-1,1);
                    cursorPosition -= 1;
                }
                return;
            }
            if (e.Key == Keys.Delete)
            {
                if (value.Length > 0)
                {
                    value = value.Remove(cursorPosition, 1);
                    cursorPosition -= 1;
                }
                return;
            }

            if (digital)
            {
                if ("1234567890".Contains(e.Character) || (e.Character == '.' && !value.Contains('.')))
                {
                    value = value.Insert(cursorPosition, e.Character.ToString());
                    cursorPosition += 1;
                }
                return;
            }
            value = value.Insert(cursorPosition, e.Character.ToString());
            cursorPosition += 1;

        }
        int len = 0;

        public override void Draw(float deltaTime)
        {
            Color backColor = Color.Black;
            Color borderColor = Color.White;
           
            if (hovering)
                backColor = new Color(20, 20, 20);
            if (focused)
                borderColor = Color.Yellow;

            Vector2 measure = Fonts.defaultFont.MeasureString(value);
            Graphic.DrawRectangle(position, size, borderColor, backColor);
            if (focused)
                Graphic.DrawRectangle(position, new Point((int)measure.X,size.Y-3), backColor);

            int h = (int)measure.Y;
            Point mpos = Input.MousePosition();
            int x = 3;

            for (int i = 0; i < value.Length && value.Length - len + i >= 0; i++)
            {

                int index = i;
                char c = value[index];
                int w = (int)Fonts.defaultFont.MeasureString(value[index].ToString()).X;

                Graphic.DrawText(c.ToString(), position + new Point(x, size.Y / 2 - h / 2), Color.White);

                x += w;

                if (focused)
                {
                    if (index == cursorPosition - 1)
                    {
                        Graphic.DrawLine(position + new Point(x, 6), position + new Point(x, 6 + h), new Color(100, 100, 100), 1);
                    }
                    
                }
                else if (x + w >= size.X)
                {
                    Graphic.DrawText("..", position + new Point(x, size.Y / 2 - h / 2), Color.White);
                    break;
                }


            }
        }
    }
}
