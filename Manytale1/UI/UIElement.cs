using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Manytale
{
    public class UIElement
    {
        public string name = "#";
        protected int border = 3;
        public delegate void EventHandler();
        public const int pixelSize = 3; 
        public Handler handler;

        public Point position;
        public Point size;
        public UIElement parent;
        public List<UIElement> childs;

        public bool hovering = false;
        public bool mousePress = false;
        bool _enabled = true;

        public bool enabled
        {
            get
            {
                return _enabled;
            }
            set
            {
                _enabled = value;
                if (value == false)
                {
                    if(Input.mouseTargeted == this)
                    {
                        Input.mouseTargeted = null;
                    }
                }
            }
        }
        public event EventHandler onHover;
        public event EventHandler onEnter;
        public event EventHandler onExit;

        public event EventHandler onClick;
        public event EventHandler onPress;
        public event EventHandler onKeyUp;
        public static int WinWidth => Graphic.application.WindowSize.X;
        public static int WinHeight => Graphic.application.WindowSize.X;

        public void DisplayBorderElement(Point position,Point size,Texture2D texture,int border, Point offsed,Point rectSize,Color color)
        {
            int b = border * pixelSize;
        }
        public void AddChild(UIElement uIElement)
        {
            childs.Add(uIElement);
            uIElement.parent = this;
        }

        public bool IsChild(UIElement uIElement)
        {
            if (uIElement == null) return false;
            if (uIElement.parent == null)
            {
                return false;
            }
            if (uIElement.parent == this)
            {
                return true;
            }
            return IsChild(uIElement.parent);
        }
        public UIElement(Handler handler)
        {
            this.handler = handler;
            childs = new List<UIElement>();
            onClick += UIElement_onClick;
            onKeyUp += UIElement_onKeyUp;
            onHover += UIElement_onHover;
            onExit += UIElement_onExit;
        }

        private void UIElement_onExit()
        {
            if (Input.mouseTargeted == this) Input.mouseTargeted = null;
        }

        private void UIElement_onHover()
        {
            Input.mouseTargeted = this;
        }
        public virtual void Init()
        {

        }
        public virtual void SetFocus()
        {
            if (handler.focusedItem != null) handler.focusedItem.FocusOff();
            
            handler.focusedItem = this;
        }
        public virtual void FocusOff()
        {
            if (handler.focusedItem != this && handler.focusedItem != null) handler.focusedItem.FocusOff();
            handler.focusedItem = null;
        }
        private void UIElement_onKeyUp()
        {
            if (Input.mouseTargeted == this)
            {
                Input.mouseTargeted = null;
            }
        }

        private void UIElement_onClick()
        {
            
        }
        public virtual void DisplayOutLine()
        {

        }


        private Container CheckContainer()
        {
            if (parent == null) return null;
            if(parent is Container)
            {
                return parent as Container;
            }
            else
            {
               return parent.CheckContainer();
            }
        }
        public bool HasTargeted()
        {
            
            if(Input.mouseTargeted == this)
            {
                return true;
            }
            else if(parent == null)
            {
                return false;
            }
            else
            {
                return parent.HasTargeted();
            }
        }
        protected bool enter => new Rectangle(position, size).Contains(Mouse.GetState().Position.X, Mouse.GetState().Position.Y)
                        && (Input.mouseTargeted == null || HasTargeted());
        public bool HasParent(UIElement uIElement)
        {
            if(parent == uIElement) return true;
            else if(parent == null)
            {
                return false;
            }
            else
            {
                return parent.HasParent(uIElement);
            }
        }
        public virtual void Update(float deltaTime)
        {
            Point mpos = Mouse.GetState().Position;
            
            if (!hovering && enter)
            {               
                hovering = true;
                if (onEnter != null) onEnter();
            }
            if (hovering && !enter)
            {
                hovering = false;
                if (onExit != null) onExit();
            }
            if (hovering)
            {
                Container a = CheckContainer();
                if (a != null)
                {
                    hovering = new Rectangle(a.position, a.size).Contains(mpos);
                }
            }
            if (hovering)
            {
                if (onHover != null) onHover();

                if (Input.MouseButtonDown(0) && onClick != null)
                {
                    onClick();
                    mousePress = true;
                }
            }
            if (mousePress && onPress != null) onPress();

            if (Input.MouseButtonUp(0) && mousePress == true)
            {
                mousePress = false;
                if (onKeyUp != null) onKeyUp();
            }
            
            for(int i =0; i < childs.Count;i++)
            {
                UIElement uIElement = childs[i];
                uIElement.Update(deltaTime);
            }
        }
        public void DrawChilds(float deltaTime)
        {
            for (int i = 0; i < childs.Count; i++)
            {
                UIElement uIElement = childs[i];
                uIElement.Draw(deltaTime);
            }
        }
        public virtual void Draw(float deltaTime)
        {           
            if ((hovering && (Input.mouseTargeted == null || HasTargeted())) || (mousePress && Input.mouseTargeted == this))
            {                
                DisplayOutLine();
            }
        }
        public virtual void FreeDraw(float deltaTime)
        {
            for (int i = 0; i < childs.Count; i++)
            {
                UIElement uIElement = childs[i];
                uIElement.FreeDraw(deltaTime);
            }
        }
    }
}
