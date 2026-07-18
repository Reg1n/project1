using System;
using System.Collections.Generic;
using System.Text;
using Manytale.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Manytale
{
    public static class Input
    {
        public static Application tf;
        private static bool[] keysPressed = new bool[254];
        private static bool[] keysDown = new bool[254];
        private static bool[] keysUp = new bool[254];


        private static bool mouseLeftButton;
        private static bool mouseRightButton;
        private static bool mouseMiddleButton;

        public static UIElement mouseTargeted = null;
        public static bool KeyPressed(Keys key)
        {
            return keysPressed[(int)key];
        }
        public static bool KeyDown(Keys key)
        {
            return keysDown[(int)key];
        }
        public static bool KeyUp(Keys key)
        {
            return keysUp[(int)key];
        }
        public static Point MousePosition()
        {
            return Mouse.GetState().Position;
        }

        public static bool MouseButtonPress(int button)
        {
            if (button == 0)
                return mouseLeftButton;
            if (button == 1)
                return mouseRightButton;
            else if (button == 2)
                return mouseMiddleButton;
            else return false;
        }
        public static bool MouseButtonDown(int button)
        {
            // if (app.IsActive == false) return false;
          
            if (button == 0)
                return !mouseLeftButton && Mouse.GetState().LeftButton == ButtonState.Pressed;
            if (button == 1)
                return !mouseRightButton && Mouse.GetState().RightButton == ButtonState.Pressed;
            else if (button == 2)
                return !mouseMiddleButton && Mouse.GetState().MiddleButton == ButtonState.Pressed;
            else return false;

        }
        public static bool MouseButtonUp(int button)
        {
           // if (app.IsActive == false) return false;

            if (button == 0)
                return mouseLeftButton && Mouse.GetState().LeftButton == ButtonState.Released;
            if (button == 1)
                return mouseRightButton && Mouse.GetState().RightButton == ButtonState.Released;
            else if (button == 2)
                return mouseMiddleButton && Mouse.GetState().MiddleButton == ButtonState.Released;
            else return false;
        }
        // public static bool GetMouseKeyPress(int button)
        public static void Update(float elapsedTime)
        {
            if(mouseTargeted is UIWindow && (mouseTargeted as UIWindow).closed)
            {
                mouseTargeted = null;
            }

            if (tf.IsActive == false) return;

            mouseLeftButton = Mouse.GetState().LeftButton == ButtonState.Pressed;
            mouseRightButton = Mouse.GetState().RightButton == ButtonState.Pressed;
            mouseMiddleButton = Mouse.GetState().MiddleButton == ButtonState.Pressed;



            for (int i = 0; i < 254; i++)
            {
                bool newValue = Keyboard.GetState().IsKeyDown((Keys)i);

                keysDown[i] = newValue == true && keysPressed[i] == false;
                keysUp[i] = newValue == false && keysPressed[i] == true;

                keysPressed[i] = newValue;
            }

        }
    }
}
